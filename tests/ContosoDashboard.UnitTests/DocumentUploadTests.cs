using ContosoDashboard.Services;
using ContosoDashboard.Data;
using ContosoDashboard.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Xunit;

namespace ContosoDashboard.UnitTests;

public class DocumentUploadTests
{
    [Fact]
    public void BatchPartialRejectionShapeIsAvailable()
    {
        var success = new DocumentUploadResult(true, "1", "Upload completed successfully.", false);
        var rejected = new DocumentUploadResult(false, null, "File exceeds the 25 MB limit.", true);
        var batch = new BatchDocumentUploadResult(new[] { success, rejected });
        Assert.Equal(2, batch.Results.Count);
        Assert.Contains(batch.Results, r => r.Success);
        Assert.Contains(batch.Results, r => r.Rejected);
    }

    [Fact]
    public async Task ValidUploadPersistsDocumentTagActivityAndFile()
    {
        await using var factory = new TestDbContextFactory();
        await using var context = factory.Create();
        var storage = new MemoryStorageDouble();
        var scanner = new ScannerDouble();
        var notifications = new NotificationService(context);
        var authorization = new DocumentAuthorization(context);
        var validator = new DocumentUploadValidator();
        var logger = NullLogger<DocumentService>.Instance;
        var service = new DocumentService(context, storage, scanner, notifications, validator, authorization, logger);
        await using var stream = new MemoryStream(new byte[] { 1, 2, 3, 4 });

        var result = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Test.pdf",
            Category = "Project Documents",
            ProjectId = 1,
            Tags = new[] { "test", "Test" },
            FileName = "Test.pdf",
            ContentType = "application/pdf",
            Size = 4,
            Stream = stream
        });

        Assert.True(result.Success, result.Message);
        Assert.Equal(1, await context.Documents.CountAsync());
        Assert.Equal(1, await context.DocumentTags.CountAsync());
        Assert.Equal(1, await context.DocumentActivities.CountAsync());
        Assert.Single(storage.Files);

        var document = await context.Documents.Include(d => d.Tags).Include(d => d.Activities).SingleAsync();
        Assert.Equal("Test.pdf", document.Title);
        Assert.Equal("Project Documents", document.Category);
        Assert.Equal(1, document.ProjectId);
        Assert.Single(document.Tags);
        Assert.Single(document.Activities);
        Assert.Equal("upload", document.Activities.Single().Action);
    }

    [Fact]
    public async Task BatchMixReturnsPerFileResultsAndPersistsOnlyValidFiles()
    {
        await using var factory = new TestDbContextFactory();
        await using var context = factory.Create();
        var storage = new MemoryStorageDouble();
        var service = new DocumentService(
            context,
            storage,
            new ScannerDouble(),
            new NotificationService(context),
            new DocumentUploadValidator(),
            new DocumentAuthorization(context),
            NullLogger<DocumentService>.Instance);

        var valid = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Valid",
            Category = "Project Documents",
            FileName = "valid.pdf",
            ContentType = "application/pdf",
            Size = 3,
            Stream = new MemoryStream(new byte[] { 1, 2, 3 })
        });
        var invalid = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Invalid",
            Category = "Project Documents",
            FileName = "invalid.exe",
            ContentType = "application/octet-stream",
            Size = 3,
            Stream = new MemoryStream(new byte[] { 1, 2, 3 })
        });

        Assert.True(valid.Success);
        Assert.False(invalid.Success);
        Assert.True(invalid.Rejected);
        Assert.Single(storage.Files);
        Assert.Equal(1, await context.Documents.CountAsync());
        Assert.Equal(1, await context.DocumentActivities.CountAsync());
    }

    [Fact]
    public async Task TagNormalizationPersistsUniqueLowercaseTags()
    {
        await using var factory = new TestDbContextFactory();
        await using var context = factory.Create();
        var storage = new MemoryStorageDouble();
        var service = new DocumentService(
            context,
            storage,
            new ScannerDouble(),
            new NotificationService(context),
            new DocumentUploadValidator(),
            new DocumentAuthorization(context),
            NullLogger<DocumentService>.Instance);

        var result = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Tags",
            Category = "Team Resources",
            Tags = new[] { "  Training ", "training", "PDF", "", "  " },
            FileName = "tags.txt",
            ContentType = "text/plain",
            Size = 3,
            Stream = new MemoryStream(new byte[] { 1, 2, 3 })
        });

        Assert.True(result.Success, result.Message);
        var tags = await context.DocumentTags.OrderBy(t => t.Tag).Select(t => t.Tag).ToListAsync();
        Assert.Equal(new[] { "pdf", "training" }, tags);
    }

    [Fact]
    public async Task MemberUploadSendsProjectNotificationAndOutsiderIsDenied()
    {
        await using var factory = new TestDbContextFactory();
        await using var context = factory.Create();
        var storage = new MemoryStorageDouble();
        var service = new DocumentService(
            context,
            storage,
            new ScannerDouble(),
            new NotificationService(context),
            new DocumentUploadValidator(),
            new DocumentAuthorization(context),
            NullLogger<DocumentService>.Instance);

        var memberUpload = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Member upload",
            Category = "Project Documents",
            ProjectId = 1,
            FileName = "member.pdf",
            ContentType = "application/pdf",
            Size = 3,
            Stream = new MemoryStream(new byte[] { 1, 2, 3 })
        });

        Assert.True(memberUpload.Success, memberUpload.Message);
        Assert.Contains(await context.Notifications.Where(n => n.UserId == 3).ToListAsync(),
            n => n.Title == "New project document");
        Assert.Contains(await context.Notifications.Where(n => n.UserId == 2).ToListAsync(),
            n => n.Title == "New project document");

        var unauthorizedProject = new Models.Project
        {
            ProjectId = 2,
            Name = "Restricted",
            ProjectManagerId = 2,
            Status = Models.ProjectStatus.Active,
            StartDate = DateTime.UtcNow,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow
        };
        context.Projects.Add(unauthorizedProject);
        await context.SaveChangesAsync();

        var outsiderUpload = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Outsider upload",
            Category = "Project Documents",
            ProjectId = 2,
            FileName = "outsider.pdf",
            ContentType = "application/pdf",
            Size = 3,
            Stream = new MemoryStream(new byte[] { 1, 2, 3 })
        });

        Assert.False(outsiderUpload.Success);
        Assert.True(outsiderUpload.Rejected);
        Assert.Equal(1, await context.Documents.CountAsync());
    }

    [Fact]
    public async Task TemporaryStorageUsesGuidNameOutsideWebRootAndPersistsPortablePath()
    {
        var root = Path.Combine(Path.GetTempPath(), $"contoso-documents-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);

        try
        {
            await using var factory = new TestDbContextFactory();
            await using var context = factory.Create();
            var storage = new LocalFileStorageService(
                Options.Create(new DocumentStorageOptions { RootPath = root, MaxFileSizeBytes = DocumentConstants.MaxFileSizeBytes }),
                Microsoft.Extensions.Logging.Abstractions.NullLogger<LocalFileStorageService>.Instance);
            var service = new DocumentService(
                context,
                storage,
                new ScannerDouble(),
                new NotificationService(context),
                new DocumentUploadValidator(),
                new DocumentAuthorization(context),
                Microsoft.Extensions.Logging.Abstractions.NullLogger<DocumentService>.Instance);
            await using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

            var result = await service.UploadAsync(4, new DocumentUploadRequest
            {
                Title = "Temporary PDF",
                Category = "Project Documents",
                FileName = "Test.pdf",
                ContentType = "application/pdf",
                Size = 3,
                Stream = stream
            });

            Assert.True(result.Success, result.Message);
            var document = await context.Documents.SingleAsync();
            Assert.DoesNotContain("wwwroot", document.StoragePath, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Test.pdf", document.StoragePath, StringComparison.OrdinalIgnoreCase);
            Assert.True(Guid.TryParseExact(Path.GetFileNameWithoutExtension(document.StoragePath), "N", out _));
            Assert.True(File.Exists(Path.Combine(root, document.StoragePath)));

            await using var downloaded = await storage.OpenReadAsync(document.StoragePath);
            Assert.NotNull(downloaded);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }
}
