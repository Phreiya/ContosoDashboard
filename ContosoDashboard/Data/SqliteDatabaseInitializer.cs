using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.Data;

public sealed class SqliteDatabaseInitializer
{
    private readonly ApplicationDbContext _context;

    public SqliteDatabaseInitializer(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.EnsureCreatedAsync(cancellationToken);
        await EnsureDocumentTablesAsync(cancellationToken);
    }

    private async Task EnsureDocumentTablesAsync(CancellationToken cancellationToken)
    {
        var documentTablesExist = await TableExistsAsync("Documents", cancellationToken)
            && await TableExistsAsync("DocumentShares", cancellationToken)
            && await TableExistsAsync("DocumentTags", cancellationToken)
            && await TableExistsAsync("DocumentActivities", cancellationToken);

        if (documentTablesExist)
            return;

        await _context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "Documents" (
                "DocumentId" INTEGER NOT NULL CONSTRAINT "PK_Documents" PRIMARY KEY AUTOINCREMENT,
                "Title" TEXT NOT NULL,
                "Description" TEXT NULL,
                "Category" TEXT NOT NULL,
                "UploaderUserId" INTEGER NOT NULL,
                "ProjectId" INTEGER NULL,
                "TaskId" INTEGER NULL,
                "StoragePath" TEXT NOT NULL,
                "OriginalFileName" TEXT NOT NULL,
                "FileSizeBytes" INTEGER NOT NULL,
                "FileType" TEXT NOT NULL,
                "UploadDateUtc" TEXT NOT NULL,
                "UpdatedDateUtc" TEXT NOT NULL,
                CONSTRAINT "FK_Documents_Users_UploaderUserId" FOREIGN KEY ("UploaderUserId") REFERENCES "Users" ("UserId") ON DELETE RESTRICT,
                CONSTRAINT "FK_Documents_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("ProjectId") ON DELETE SET NULL,
                CONSTRAINT "FK_Documents_Tasks_TaskId" FOREIGN KEY ("TaskId") REFERENCES "Tasks" ("TaskId") ON DELETE SET NULL
            );
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "DocumentShares" (
                "DocumentShareId" INTEGER NOT NULL CONSTRAINT "PK_DocumentShares" PRIMARY KEY AUTOINCREMENT,
                "DocumentId" INTEGER NOT NULL,
                "RecipientUserId" INTEGER NULL,
                "TeamKey" TEXT NULL,
                "SharedByUserId" INTEGER NOT NULL,
                "SharedAtUtc" TEXT NOT NULL,
                CONSTRAINT "FK_DocumentShares_Documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES "Documents" ("DocumentId") ON DELETE CASCADE,
                CONSTRAINT "FK_DocumentShares_Users_RecipientUserId" FOREIGN KEY ("RecipientUserId") REFERENCES "Users" ("UserId") ON DELETE CASCADE,
                CONSTRAINT "FK_DocumentShares_Users_SharedByUserId" FOREIGN KEY ("SharedByUserId") REFERENCES "Users" ("UserId") ON DELETE RESTRICT
            );
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "DocumentTags" (
                "DocumentTagId" INTEGER NOT NULL CONSTRAINT "PK_DocumentTags" PRIMARY KEY AUTOINCREMENT,
                "DocumentId" INTEGER NOT NULL,
                "Tag" TEXT NOT NULL,
                CONSTRAINT "FK_DocumentTags_Documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES "Documents" ("DocumentId") ON DELETE CASCADE
            );
            """, cancellationToken);

        await _context.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "DocumentActivities" (
                "DocumentActivityId" INTEGER NOT NULL CONSTRAINT "PK_DocumentActivities" PRIMARY KEY AUTOINCREMENT,
                "DocumentId" INTEGER NULL,
                "ActorUserId" INTEGER NOT NULL,
                "Action" TEXT NOT NULL,
                "OccurredAtUtc" TEXT NOT NULL,
                "Details" TEXT NULL,
                CONSTRAINT "FK_DocumentActivities_Documents_DocumentId" FOREIGN KEY ("DocumentId") REFERENCES "Documents" ("DocumentId") ON DELETE SET NULL,
                CONSTRAINT "FK_DocumentActivities_Users_ActorUserId" FOREIGN KEY ("ActorUserId") REFERENCES "Users" ("UserId") ON DELETE RESTRICT
            );
            """, cancellationToken);

        await CreateDocumentIndexesAsync(cancellationToken);
    }

    private async Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken)
    {
        await _context.Database.OpenConnectionAsync(cancellationToken);
        await using var command = _context.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name;";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "$name";
        parameter.Value = tableName;
        command.Parameters.Add(parameter);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        await _context.Database.CloseConnectionAsync();
        return Convert.ToInt32(result) == 1;
    }

    private async Task CreateDocumentIndexesAsync(CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlRawAsync(
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Documents_StoragePath\" ON \"Documents\" (\"StoragePath\");",
            cancellationToken);
        var indexes = new[]
        {
            "CREATE INDEX IF NOT EXISTS \"IX_Documents_UploaderUserId\" ON \"Documents\" (\"UploaderUserId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_Documents_ProjectId\" ON \"Documents\" (\"ProjectId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_Documents_TaskId\" ON \"Documents\" (\"TaskId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_Documents_UploadDateUtc\" ON \"Documents\" (\"UploadDateUtc\");",
            "CREATE INDEX IF NOT EXISTS \"IX_Documents_Category\" ON \"Documents\" (\"Category\");",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_DocumentTags_DocumentId_Tag\" ON \"DocumentTags\" (\"DocumentId\", \"Tag\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentShares_DocumentId\" ON \"DocumentShares\" (\"DocumentId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentShares_RecipientUserId\" ON \"DocumentShares\" (\"RecipientUserId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentShares_TeamKey\" ON \"DocumentShares\" (\"TeamKey\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentActivities_DocumentId\" ON \"DocumentActivities\" (\"DocumentId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentActivities_ActorUserId\" ON \"DocumentActivities\" (\"ActorUserId\");",
            "CREATE INDEX IF NOT EXISTS \"IX_DocumentActivities_OccurredAtUtc\" ON \"DocumentActivities\" (\"OccurredAtUtc\");"
        };
        foreach (var index in indexes)
            await _context.Database.ExecuteSqlRawAsync(index, cancellationToken);
    }
}
