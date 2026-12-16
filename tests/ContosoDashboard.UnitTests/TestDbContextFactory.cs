using ContosoDashboard.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.UnitTests;

public sealed class TestDbContextFactory : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    public TestDbContextFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }
    public ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
    public ValueTask DisposeAsync() => _connection.DisposeAsync();
}
