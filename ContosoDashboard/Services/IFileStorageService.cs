namespace ContosoDashboard.Services;

public interface IFileStorageService
{
    Task<string> StoreAsync(Stream content, string originalFileName, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string storagePath, CancellationToken cancellationToken = default);
}
