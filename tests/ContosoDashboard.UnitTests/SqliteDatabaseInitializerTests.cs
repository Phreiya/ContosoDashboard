using ContosoDashboard.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContosoDashboard.UnitTests;

public sealed class SqliteDatabaseInitializerTests
{
    [Fact]
    public async Task ExistingDatabaseGetsDocumentTablesWithoutLosingCoreTables()
    {
        var tempPath = Path.GetTempFileName();
        var connectionString = $"Data Source={tempPath}";

        try
        {
            await using var connection = new SqliteConnection(connectionString);
            await connection.OpenAsync();
            await using (var command = connection.CreateCommand())
            {
                command.CommandText = """
                    CREATE TABLE "Users" (
                        "UserId" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
                        "Email" TEXT NOT NULL
                    );
                    """;
                await command.ExecuteNonQueryAsync();
            }

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;
            await using var context = new ApplicationDbContext(options);
            var initializer = new SqliteDatabaseInitializer(context);
            await initializer.InitializeAsync();

            await using var check = connection.CreateCommand();
            check.CommandText =
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name IN " +
                "('Users','Documents','DocumentShares','DocumentTags','DocumentActivities');";
            Assert.Equal(5L, Convert.ToInt64(await check.ExecuteScalarAsync()));

            check.CommandText = "SELECT COUNT(*) FROM \"Users\";";
            Assert.Equal(0L, Convert.ToInt64(await check.ExecuteScalarAsync()));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(tempPath);
        }
    }
}
