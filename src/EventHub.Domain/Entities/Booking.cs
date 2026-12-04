using EventHub.Domain.Enums;

namespace EventHub.Domain.Entities;

public sealed class Booking
{
    public Guid? RequestId { get; set; }
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid ParticipantId { get; set; }
    public BookingStatus Status { get; set; }
    public AttendanceStatus Attendance { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CancelledAt { get; set; }
    public byte[]? Version { get; set; }
}
