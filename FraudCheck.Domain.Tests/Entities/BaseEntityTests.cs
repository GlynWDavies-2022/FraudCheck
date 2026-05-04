using FraudCheck.Domain.Entities;
using Microsoft.Extensions.Time.Testing;
using Xunit.Sdk;

namespace FraudCheck.Domain.Tests.Entities;

public class BaseEntityTests
{
    [Fact]
    public void Constructor_SetsDateCreated_ShouldSetDateAndTimeCorrectly()
    {
        // Arrange

        var fixedTime = new DateTime(2026, 5, 4, 19, 10, 0, DateTimeKind.Utc);

        var fakeTimeProvider = new FakeTimeProvider(fixedTime);

        BaseEntity.SetTimeProvider(fakeTimeProvider);

        // Act

        var entity = new BaseEntity
        {
            CreatedBy = "System",
            UpdatedBy = "System",
        };

        // Assert

        Assert.Equal(fixedTime, entity.DateCreated);
    }

    [Fact]
    public void Constructor_SetsDateUpdated_ShouldSetDateAndTimeCorrectly()
    {
        // Arrange

        var fixedTime = new DateTime(2026, 5, 4, 19, 10, 0, DateTimeKind.Utc);

        var fakeTimeProvider = new FakeTimeProvider(fixedTime);

        BaseEntity.SetTimeProvider(fakeTimeProvider);

        // Act

        var entity = new BaseEntity
        {
            CreatedBy = "System",
            UpdatedBy = "System",
        };

        // Assert

        Assert.Equal(fixedTime, entity.DateUpdated);
    }
}
