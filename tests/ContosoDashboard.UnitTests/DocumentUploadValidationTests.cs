using ContosoDashboard.Services;
using Xunit;

namespace ContosoDashboard.UnitTests;

public class DocumentUploadValidationTests
{
    private readonly DocumentUploadValidator _validator = new();

    [Fact]
    public void RejectsUnsupportedAndMimeMismatch()
    {
        var unsupported = new DocumentUploadRequest { Title = "A", Category = "Policy", FileName = "x.exe", ContentType = "application/octet-stream", Size = 10, Stream = new MemoryStream(new byte[10]) };
        Assert.NotNull(_validator.Validate(unsupported));

        var mismatch = new DocumentUploadRequest { Title = "A", Category = "Policy", FileName = "x.pdf", ContentType = "text/plain", Size = 10, Stream = new MemoryStream(new byte[10]) };
        Assert.NotNull(_validator.Validate(mismatch));
    }

    [Fact]
    public void RejectsOversizedAndMissingTitleCategory()
    {
        var oversized = new DocumentUploadRequest { Title = "A", Category = "Policy", FileName = "x.pdf", ContentType = "application/pdf", Size = DocumentConstants.MaxFileSizeBytes + 1, Stream = new MemoryStream() };
        Assert.NotNull(_validator.Validate(oversized));
        var missing = new DocumentUploadRequest { FileName = "x.pdf", ContentType = "application/pdf", Size = 10, Stream = new MemoryStream(new byte[10]) };
        Assert.NotNull(_validator.Validate(missing));
    }

    [Fact]
    public void RejectsEmptyFilesAndAcceptsMaximumSize()
    {
        var empty = new DocumentUploadRequest
        {
            Title = "Empty",
            Category = "Policy",
            FileName = "empty.pdf",
            ContentType = "application/pdf",
            Size = 0,
            Stream = new MemoryStream()
        };
        Assert.Equal("File is empty.", _validator.Validate(empty));

        var maximum = new DocumentUploadRequest
        {
            Title = "Maximum",
            Category = "Policy",
            FileName = "maximum.pdf",
            ContentType = "application/pdf",
            Size = DocumentConstants.MaxFileSizeBytes,
            Stream = new MemoryStream(new byte[1])
        };
        Assert.Null(_validator.Validate(maximum));
    }

    [Theory]
    [InlineData("x.pdf", "application/pdf")]
    [InlineData("x.doc", "application/msword")]
    [InlineData("x.docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document")]
    [InlineData("x.xls", "application/vnd.ms-excel")]
    [InlineData("x.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [InlineData("x.ppt", "application/vnd.ms-powerpoint")]
    [InlineData("x.pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation")]
    [InlineData("x.txt", "text/plain")]
    [InlineData("x.jpg", "image/jpeg")]
    [InlineData("x.jpeg", "image/jpeg")]
    [InlineData("x.png", "image/png")]
    public void AcceptsSupportedExtensionAndMimePairs(string fileName, string contentType)
    {
        var request = new DocumentUploadRequest
        {
            Title = "Supported",
            Category = "Policy",
            FileName = fileName,
            ContentType = contentType,
            Size = 10,
            Stream = new MemoryStream(new byte[10])
        };
        Assert.Null(_validator.Validate(request));
    }
}
