using DataLibrary;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public static class DbContextHelper
{
    public static AppDbContext CreateInMemoryDbContext(
        string dbName, Action<AppDbContext>? seedData = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
                          .UseInMemoryDatabase(dbName)
                          .Options;

        var dbContext = new AppDbContext(options);

        seedData?.Invoke(dbContext);

        return dbContext;
    }
}
public class TestDatabaseFixture : IDisposable
{
    public AppDbContext DbContext { get; }

    public TestDatabaseFixture()
    {
        DbContext = DbContextHelper.CreateInMemoryDbContext(
            "SharedDatabase",
            db =>
            {
                db.Users.Add(new User { Id = 1, Email = "user1@test.com",
                                        HashedPassword = "1234" });
                db.Users.Add(new User { Id = 2, Email = "uesr2@test.com",
                                        HashedPassword = "1234" });
                db.SaveChanges();
            });
    }

    public void Dispose()
    {
        DbContext.ChangeTracker.Clear();
        DbContext.Users.RemoveRange(DbContext.Users);
        DbContext.SaveChanges();
        DbContext.Dispose();
    }
}
