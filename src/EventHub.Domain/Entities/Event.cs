using EventHub.Domain.Enums;

namespace EventHub.Domain.Entities;

public sealed class Event
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public Guid OrganiserId { get; set; }
    public Guid CategoryId { get; set; }
    public EventType Type { get; set; }
    public string? Venue { get; set; }
    public string? MeetingLink { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public DateTimeOffset RegistrationClosesAt { get; set; }
    public int Capacity { get; set; }
    public EventStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public byte[]? Version { get; set; }
}
