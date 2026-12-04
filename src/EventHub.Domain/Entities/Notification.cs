namespace EventHub.Domain.Entities;

public sealed class Notification
{
    public Guid? ReminderBookingId { get; set; }
    public Guid Id { get; set; }
    public Guid RecipientId { get; set; }
    public Guid? EventId { get; set; }
    public required string Kind { get; set; }
    public required string Message { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReadAt { get; set; }
}
