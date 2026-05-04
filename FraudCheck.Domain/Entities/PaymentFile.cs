namespace FraudCheck.Domain.Entities;

public class PaymentFile : BaseEntity
{
    public required string FileName { get; set; }
    public required DateTime Timestamp { get; set; }
    public ICollection<Payment> Payments { get; set; } = [];
    public int PaymentCount 
    {
        get => Payments.Count;
    }
    public bool IsProcessed { get; set; }
}
