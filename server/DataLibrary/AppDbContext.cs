using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLibrary;

public partial class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<User> Users => Set<User>();
}
