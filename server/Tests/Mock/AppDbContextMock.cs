using DataLibrary;
using Microsoft.EntityFrameworkCore;

namespace Tests.Mocks;

public static class DbContextHelper
{
    public static AppDbContext CreateInMemoryDbContext(string? dbName = null)
    {
        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(dbName ?? Guid.NewGuid().ToString())
                .Options;

        return new AppDbContext(options);
    }
}

public class TestDatabaseFixture : IDisposable
{
    public AppDbContext DbContext { get; }

    public TestDatabaseFixture()
    {
        DbContext =
            DbContextHelper.CreateInMemoryDbContext(Guid.NewGuid().ToString());
    }

    public void Dispose()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Dispose();
    }
}
