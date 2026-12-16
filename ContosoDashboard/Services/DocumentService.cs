using ContosoDashboard.Data;
using ContosoDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.Services;

public sealed class DocumentService : IDocumentService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _storage;
    private readonly ILocalMalwareScanner _scanner;
    private readonly INotificationService _notifications;
    private readonly DocumentUploadValidator _validator;
    private readonly DocumentAuthorization _authorization;
    private readonly ILogger<DocumentService> _logger;

    public DocumentService(ApplicationDbContext context, IFileStorageService storage, ILocalMalwareScanner scanner,
        INotificationService notifications, DocumentUploadValidator validator, DocumentAuthorization authorization,
        ILogger<DocumentService> logger)
    {
        _context = context; _storage = storage; _scanner = scanner; _notifications = notifications;
        _validator = validator; _authorization = authorization; _logger = logger;
    }

    public async Task<DocumentUploadResult> UploadAsync(int requestingUserId, DocumentUploadRequest request, CancellationToken cancellationToken = default)
    {
        var validationError = _validator.Validate(request);
        if (validationError is not null) return new(false, null, validationError, true);
        if (!await _authorization.CanUploadToProjectAsync(requestingUserId, request.ProjectId))
            return new(false, null, "You are not authorized to upload to this project.", true);
        if (request.Stream is null) return new(false, null, "The uploaded file stream is unavailable.", true);

        await using var temporary = new MemoryStream();
        await request.Stream.CopyToAsync(temporary, cancellationToken);
        if (temporary.Length != request.Size) return new(false, null, "The uploaded file size changed during transfer.", true);
        temporary.Position = 0;

        var scan = await _scanner.ScanAsync(temporary, request.FileName, cancellationToken);
        if (!scan.IsExplicitClean) return new(false, null, $"Upload rejected by malware scan: {scan.Status}.", true);

        string? storagePath = null;
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaction = null;
        try
        {
            temporary.Position = 0;
            storagePath = await _storage.StoreAsync(temporary, request.FileName, cancellationToken);
            transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var document = new Document
            {
                Title = request.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                Category = request.Category.Trim(),
                UploaderUserId = requestingUserId,
                ProjectId = request.ProjectId,
                TaskId = request.TaskId,
                StoragePath = storagePath,
                OriginalFileName = request.FileName,
                FileSizeBytes = request.Size,
                FileType = request.ContentType,
                UploadDateUtc = DateTime.UtcNow,
                UpdatedDateUtc = DateTime.UtcNow
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);

            var normalizedTags = request.Tags
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Select(t => t.Trim().ToLowerInvariant())
                .Where(t => t.Length <= 100)
                .Distinct(StringComparer.Ordinal)
                .ToList();
            foreach (var tag in normalizedTags)
                _context.DocumentTags.Add(new DocumentTag { DocumentId = document.DocumentId, Tag = tag });

            _context.DocumentActivities.Add(new DocumentActivity
            {
                DocumentId = document.DocumentId,
                ActorUserId = requestingUserId,
                Action = "upload",
                Details = "Document upload completed"
            });
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            await transaction.DisposeAsync();
            transaction = null;

            if (document.ProjectId.HasValue)
            {
                var project = await _context.Projects.Include(p => p.ProjectMembers).FirstOrDefaultAsync(p => p.ProjectId == document.ProjectId, cancellationToken);
                if (project is not null)
                {
                    var recipientIds = project.ProjectMembers.Select(m => m.UserId).Concat(new[] { project.ProjectManagerId }).Distinct();
                    foreach (var recipientId in recipientIds.Where(id => id != requestingUserId))
                        await _notifications.CreateNotificationAsync(new Notification
                        {
                            UserId = recipientId,
                            Title = "New project document",
                            Message = $"{document.Title} was uploaded to {project.Name}.",
                            Type = NotificationType.ProjectUpdate,
                            Priority = NotificationPriority.Informational
                        });
                }
            }

            _logger.LogInformation("Document upload completed for actor {UserId}.", requestingUserId);
            return new(true, document.DocumentId.ToString(), "Upload completed successfully.", false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Document upload failed for actor {UserId}.", requestingUserId);
            if (transaction is not null)
            {
                try { await transaction.RollbackAsync(cancellationToken); }
                catch (Exception rollbackError) { _logger.LogError(rollbackError, "Failed to roll back document metadata transaction."); }
                await transaction.DisposeAsync();
            }
            foreach (var entry in _context.ChangeTracker.Entries<Document>())
                entry.State = EntityState.Detached;
            foreach (var entry in _context.ChangeTracker.Entries<DocumentTag>())
                entry.State = EntityState.Detached;
            foreach (var entry in _context.ChangeTracker.Entries<DocumentActivity>())
                entry.State = EntityState.Detached;
            if (storagePath is not null)
            {
                try { await _storage.DeleteAsync(storagePath, cancellationToken); }
                catch (Exception cleanupError) { _logger.LogError(cleanupError, "Failed to clean up document storage after metadata failure."); }
            }
            return new(false, null, "Upload failed while storing or recording the document.", false);
        }
    }

    public async Task<DocumentStreamResult> GetDownloadStreamAsync(int requestingUserId, int documentId, CancellationToken cancellationToken = default)
    {
        var (allowed, document) = await _authorization.GetAuthorizedDocumentAsync(requestingUserId, documentId);
        if (!allowed || document is null) return new(false, null, null, null);
        var stream = await _storage.OpenReadAsync(document.StoragePath, cancellationToken);
        if (stream is null) return new(false, null, null, null);
        return new(true, stream, document.FileType, document.OriginalFileName);
    }

    public async Task<DocumentStreamResult> GetPreviewStreamAsync(int requestingUserId, int documentId, CancellationToken cancellationToken = default)
    {
        var (allowed, document) = await _authorization.GetAuthorizedDocumentAsync(requestingUserId, documentId);
        if (!allowed || document is null) return new(false, null, null, null);
        if (document.FileType != "application/pdf" && document.FileType != "image/jpeg" && document.FileType != "image/png")
            return new(false, null, null, null);
        var stream = await _storage.OpenReadAsync(document.StoragePath, cancellationToken);
        return stream is null ? new(false, null, null, null) : new(true, stream, document.FileType, document.OriginalFileName);
    }
}
