namespace ContosoDashboard.Services;

public sealed class DocumentUploadRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Category { get; init; } = string.Empty;
    public int? ProjectId { get; init; }
    public int? TaskId { get; init; }
    public IReadOnlyCollection<string> Tags { get; init; } = Array.Empty<string>();
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long Size { get; init; }
    public Stream? Stream { get; init; }
}

public sealed record DocumentUploadResult(bool Success, string? DocumentId, string Message, bool Rejected);
public sealed record BatchDocumentUploadResult(IReadOnlyList<DocumentUploadResult> Results);
public sealed record DocumentStreamResult(bool Authorized, Stream? Stream, string? ContentType, string? FileName);
