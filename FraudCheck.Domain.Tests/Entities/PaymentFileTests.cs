using FraudCheck.Domain.Entities;

namespace FraudCheck.Domain.Tests.Entities;

public class PaymentFileTests
{
    [Fact]
    public void PaymentCountPropertyGetter_CountPayments_ShouldReturnCorrectCount()
    {
        // Arrange

        var paymentFile = new PaymentFile
        {
            CreatedBy = "System",
            UpdatedBy = "System",
            FileName = "TestFile",
            Timestamp = DateTime.Now,
            Payments = 
            [
                new Payment 
                { 
                    Id = 1,
                    CreatedBy = "System",
                    UpdatedBy = "System",
                    Payee = "Olivia Dunham",
                    SortCode = "123456",
                    AccountNumber = "12345678",
                    Timestamp = DateTime.UtcNow,
                    Amount = 125000,
                    Reference = "123 High Street",
                    IsProcessed = true,
                    PaymentFile = null!,
                    PaymentFileId = 1
                }
            ]
        };

        // Act

        var paymentCount = paymentFile.PaymentCount;

        // Assert

        Assert.Equal(1, paymentCount);
    }
}
