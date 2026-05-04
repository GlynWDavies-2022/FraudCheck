namespace FraudCheck.Domain.Entities;

public class Bank
{
    public required string Name { get; set; }
    public required int PaymentLayoutId { get; set; }
    public required PaymentLayout PaymentLayout { get; set; }
}
