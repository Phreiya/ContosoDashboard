using Microsoft.Extensions.Options;

namespace ContosoDashboard.Services;

public sealed class DocumentStorageOptions
{
    public string RootPath { get; set; } = "../document-storage";
    public long MaxFileSizeBytes { get; set; } = DocumentConstants.MaxFileSizeBytes;
}

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(IOptions<DocumentStorageOptions> options, ILogger<LocalFileStorageService> logger)
    {
        _rootPath = Path.GetFullPath(options.Value.RootPath);
        _logger = logger;
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> StoreAsync(Stream content, string originalFileName, CancellationToken cancellationToken = default)
    {
        var relativePath = $"{Guid.NewGuid():N}{GetExtension(originalFileName)}";
        var fullPath = Path.Combine(_rootPath, relativePath);
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, FileOptions.Asynchronous);
        await content.CopyToAsync(output, cancellationToken);
        _logger.LogInformation("Stored document in local storage.");
        return relativePath;
    }

    public Task<Stream?> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storagePath);
        Stream? stream = File.Exists(fullPath) ? new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.Asynchronous) : null;
        return Task.FromResult(stream);
    }

    public Task<bool> DeleteAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolveSafePath(storagePath);
        if (!File.Exists(fullPath)) return Task.FromResult(false);
        File.Delete(fullPath);
        return Task.FromResult(true);
    }

    private string ResolveSafePath(string storagePath)
    {
        var fileName = Path.GetFileName(storagePath);
        if (!string.Equals(fileName, storagePath, StringComparison.Ordinal)) throw new InvalidOperationException("Invalid storage path.");
        return Path.Combine(_rootPath, fileName);
    }

    private static string GetExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        return extension.Length <= 10 ? extension : string.Empty;
    }
}
