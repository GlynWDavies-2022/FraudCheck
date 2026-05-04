namespace FraudCheck.Domain.Entities;

public class Payment : BaseEntity
{
    public required string Payee { get; set; }
    public required string SortCode { get; set; }
    public required string AccountNumber { get; set; }
    public required DateTime Timestamp { get; set; }
    public required decimal Amount { get; set; }
    public required string Reference {  get; set; }
    public required bool IsProcessed { get; set; }
    public required PaymentFile PaymentFile { get; set; }
    public required int PaymentFileId { get; set; }
}
