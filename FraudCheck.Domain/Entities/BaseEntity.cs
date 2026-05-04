namespace FraudCheck.Domain.Entities;

public class BaseEntity
{
    public int Id { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public required string CreatedBy { get; set; }
    public DateTime DateUpdated { get; set; } = DateTime.UtcNow;
    public required string UpdatedBy { get; set; }
}
