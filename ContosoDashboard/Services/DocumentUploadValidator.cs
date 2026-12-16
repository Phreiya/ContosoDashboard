using System.IO;

namespace ContosoDashboard.Services;

public sealed class DocumentUploadValidator
{
    public string? Validate(DocumentUploadRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) return "Title is required.";
        if (string.IsNullOrWhiteSpace(request.Category)) return "Category is required.";
        if (request.Size < 1) return "File is empty.";
        if (request.Size > DocumentConstants.MaxFileSizeBytes) return "File exceeds the 25 MB limit.";
        var extension = Path.GetExtension(request.FileName).TrimStart('.').ToLowerInvariant();
        if (!DocumentConstants.AllowedTypes.TryGetValue(extension, out var allowedMimeTypes))
            return "The file extension is unsupported.";
        if (!allowedMimeTypes.Contains(request.ContentType))
            return "The file MIME type does not match the supported file type.";
        if (request.Stream is null) return "The uploaded file stream is unavailable.";
        return null;
    }
}
