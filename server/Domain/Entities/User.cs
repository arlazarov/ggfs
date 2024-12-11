namespace Domain.Entities;

public class User : BaseEntity
{
    public required string Email { get; set; }
    public required string HashedPassword { get; set; }
}
