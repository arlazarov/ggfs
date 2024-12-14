using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces;

public interface IAppDbContext
{
    Task<int> SaveChangesAsync(CancellationToken ct);
    DbSet<TEntity> Set<TEntity>()
        where TEntity : class; DbSet<User> Users { get; }
}
