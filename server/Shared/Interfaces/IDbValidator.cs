namespace Shared.Interfaces;

public interface IDbValidator
{
    Task<bool> IsEmailExists(string email, int? id, CancellationToken ct);
}
