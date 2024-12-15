using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Application.Interfaces;

public interface IAppDbContext
{
    EntityEntry Entry(object entity);
    Task<int> SaveChangesAsync(CancellationToken ct);

    DbSet<User> Users { get; }
}
