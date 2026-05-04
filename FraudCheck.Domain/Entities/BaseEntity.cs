namespace FraudCheck.Domain.Entities;

public class BaseEntity
{
    private static TimeProvider _timeProvider = TimeProvider.System;

    public int Id { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public required string CreatedBy { get; set; }
    public DateTime DateUpdated { get; set; } = DateTime.UtcNow;
    public required string UpdatedBy { get; set; }

    public BaseEntity()
    {
        DateCreated = _timeProvider.GetUtcNow().DateTime;
        DateUpdated = _timeProvider.GetUtcNow().DateTime;
    }

    public static void SetTimeProvider(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }
}
