namespace Domain.Entities;

public class BaseEntity
{
    public int Id { get; set; }
    public DateTime DateCreated { get; set; }
    public string CreatedBy { get; set; } = "System";
    public DateTime DateModified { get; set; }
    public string ModifiedBy { get; set; } = "System";
    public bool IsDeleted { get; set; } = false;
}
