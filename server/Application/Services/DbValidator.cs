using Microsoft.EntityFrameworkCore;
using Shared.Interfaces;

namespace Application.Services;

public class DbValidator : IDbValidator
{
    private readonly IAppDbContext _dbContext;

    public DbValidator(IAppDbContext dbContext) => _dbContext = dbContext;

    public async Task<bool> IsEmailExists(string email, int? id,
                                          CancellationToken ct)
    {
        email = email.Trim().ToLower();
        return await _dbContext.Users.AsNoTracking().AnyAsync(
            x => x.Email.ToLower() == email &&
                 (!id.HasValue || x.Id != id.Value),
            ct);
    }
}
