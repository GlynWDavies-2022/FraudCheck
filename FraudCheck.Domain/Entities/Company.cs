namespace FraudCheck.Domain.Entities;

public class Company : BaseEntity
{
    public required string ServiceUserNumber { get; set; } = "000000";
    public required string Name { get; set; }

}
