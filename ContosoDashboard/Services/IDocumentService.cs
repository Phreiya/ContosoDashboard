namespace ContosoDashboard.Services;

public interface IDocumentService
{
    Task<DocumentUploadResult> UploadAsync(int requestingUserId, DocumentUploadRequest request, CancellationToken cancellationToken = default);
    Task<DocumentStreamResult> GetDownloadStreamAsync(int requestingUserId, int documentId, CancellationToken cancellationToken = default);
    Task<DocumentStreamResult> GetPreviewStreamAsync(int requestingUserId, int documentId, CancellationToken cancellationToken = default);
}
