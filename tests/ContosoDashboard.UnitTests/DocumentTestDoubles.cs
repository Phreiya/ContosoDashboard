using ContosoDashboard.Services;

namespace ContosoDashboard.UnitTests;

public sealed class MemoryStorageDouble : IFileStorageService
{
    public Dictionary<string, byte[]> Files { get; } = new();
    public bool FailStore { get; set; }
    public async Task<string> StoreAsync(Stream content, string originalFileName, CancellationToken cancellationToken = default)
    {
        if (FailStore) throw new IOException("storage failure");
        using var copy = new MemoryStream();
        await content.CopyToAsync(copy, cancellationToken);
        var path = Guid.NewGuid().ToString("N") + Path.GetExtension(originalFileName);
        Files[path] = copy.ToArray();
        return path;
    }
    public Task<Stream?> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        Stream? stream = Files.TryGetValue(storagePath, out var bytes) ? new MemoryStream(bytes) : null;
        return Task.FromResult(stream);
    }
    public Task<bool> DeleteAsync(string storagePath, CancellationToken cancellationToken = default)
        => Task.FromResult(Files.Remove(storagePath));
}

public sealed class ScannerDouble : ILocalMalwareScanner
{
    public MalwareScanResult Result { get; set; } = new(MalwareScanStatus.Clean);
    public Task<MalwareScanResult> ScanAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);
}
