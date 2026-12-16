using Xunit;
using ContosoDashboard.Data;
using ContosoDashboard.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ContosoDashboard.UnitTests;

public class DocumentUploadRollbackTests
{
    [Fact]
    public async Task StorageFailureLeavesNoMemoryFiles()
    {
        var storage = new MemoryStorageDouble { FailStore = true };
        await Assert.ThrowsAsync<IOException>(() => storage.StoreAsync(new MemoryStream(new byte[10]), "file.pdf"));
        Assert.Empty(storage.Files);
    }

    [Fact]
    public async Task MetadataFailureDeletesStoredFileAndRollsBackDatabase()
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
        await using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        var result = await service.UploadAsync(999, new DocumentUploadRequest
        {
            Title = "Rolled back",
            Category = "Project Documents",
            FileName = "rollback.pdf",
            ContentType = "application/pdf",
            Size = 3,
            Stream = stream
        });

        Assert.False(result.Success);
        Assert.Empty(storage.Files);
        Assert.Equal(0, await context.Documents.CountAsync());
        Assert.Equal(0, await context.DocumentTags.CountAsync());
        Assert.Equal(0, await context.DocumentActivities.CountAsync());
    }
}
