using ContosoDashboard.Services;
using ContosoDashboard.Data;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContosoDashboard.UnitTests;

public class DocumentScannerFailClosedTests
{
    [Theory]
    [InlineData(MalwareScanStatus.Unavailable)]
    [InlineData(MalwareScanStatus.Failed)]
    [InlineData(MalwareScanStatus.TimedOut)]
    [InlineData(MalwareScanStatus.Invalid)]
    [InlineData(MalwareScanStatus.Infected)]
    public void RequiresExplicitClean(MalwareScanStatus status)
    {
        var result = new MalwareScanResult(status);
        Assert.False(result.IsExplicitClean);
    }

    [Theory]
    [InlineData(MalwareScanStatus.Unavailable)]
    [InlineData(MalwareScanStatus.Failed)]
    [InlineData(MalwareScanStatus.TimedOut)]
    [InlineData(MalwareScanStatus.Invalid)]
    [InlineData(MalwareScanStatus.Infected)]
    public async Task ScannerRejectionCreatesNoMetadataTagsActivitiesOrStorage(MalwareScanStatus status)
    {
        await using var factory = new TestDbContextFactory();
        await using var context = factory.Create();
        var storage = new MemoryStorageDouble();
        var scanner = new ScannerDouble { Result = new MalwareScanResult(status) };
        var service = new DocumentService(
            context,
            storage,
            scanner,
            new NotificationService(context),
            new DocumentUploadValidator(),
            new DocumentAuthorization(context),
            NullLogger<DocumentService>.Instance);
        await using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        var result = await service.UploadAsync(4, new DocumentUploadRequest
        {
            Title = "Unsafe.pdf",
            Category = "Project Documents",
            FileName = "Unsafe.pdf",
            ContentType = "application/pdf",
            Size = 3,
            Stream = stream
        });

        Assert.False(result.Success);
        Assert.True(result.Rejected);
        Assert.Empty(storage.Files);
        Assert.Equal(0, await context.Documents.CountAsync());
        Assert.Equal(0, await context.DocumentTags.CountAsync());
        Assert.Equal(0, await context.DocumentActivities.CountAsync());
    }
}
