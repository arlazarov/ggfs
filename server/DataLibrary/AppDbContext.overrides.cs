using System.Reflection;
using Domain.Entities;
using Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace DataLibrary;

public partial class AppDbContext
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        OnBeforeSave();
        return await base.SaveChangesAsync(ct);
    }

    private void OnBeforeSave()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State != EntityState.Unchanged &&
                entry.Entity is BaseEntity trackable)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        trackable.DateCreated = Time.Now;
                        trackable.DateModified = Time.Now;
                        break;
                    case EntityState.Modified:
                        trackable.DateModified = Time.Now;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
