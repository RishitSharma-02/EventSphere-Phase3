using System.ComponentModel.DataAnnotations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;

namespace EventHub.Application.Operations;

public sealed class RuleException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
    public static RuleException Missing() => new(404, "Resource not found.");
    public static RuleException Denied() => new(403, "Access denied.");
    public static RuleException Conflict(string message) => new(409, message);
    public static RuleException Invalid(string message) => new(400, message);
}

public sealed record Actor(Guid Id, string Role)
{
    public bool Admin => Role == Roles.SuperAdmin;
    public void RequireManager(Guid owner)
    {
        if (!Admin && (Role != Roles.Organiser || owner != Id)) throw RuleException.Denied();
    }
}
public class PageQuery
{
    [Range(1, 1000000)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
    [StringLength(160)] public string? Search { get; init; }
}
public sealed record Page<T>(List<T> Items, int Total, int PageNumber, int PageSize);
public sealed class UserQuery : PageQuery
{
    public string? Role { get; init; }
    public bool? IsActive { get; init; }
}
public sealed class EventQuery : PageQuery
{
    public Guid? CategoryId { get; init; }
    public EventStatus? Status { get; init; }
    public EventType? Type { get; init; }
    public DateTimeOffset? From { get; init; }
    public DateTimeOffset? Until { get; init; }
    [RegularExpression("^(start|start-desc|title)$")] public string Sort { get; init; } = "start";
}
public sealed class BookingQuery : PageQuery
{
    public Guid? EventId { get; init; }
    public BookingStatus? Status { get; init; }
    public AttendanceStatus? Attendance { get; init; }
}
public sealed class EventInput
{
    [Required, StringLength(180)] public required string Title { get; init; }
    [Required, StringLength(4000)] public required string Description { get; init; }
    public required Guid CategoryId { get; init; }
    public Guid? OrganiserId { get; init; }
    public required EventType Type { get; init; }
    [StringLength(300)] public string? Venue { get; init; }
    [StringLength(2048)] public string? MeetingLink { get; init; }
    public required DateTimeOffset StartsAt { get; init; }
    public required DateTimeOffset EndsAt { get; init; }
    public required DateTimeOffset RegistrationClosesAt { get; init; }
    [Range(1, int.MaxValue)] public required int Capacity { get; init; }
}
public sealed record CategoryInput([Required, StringLength(100)] string Name);
public sealed record CategoryView(Guid Id, string Name);
public sealed record EventView(Guid Id, string Title, string Description, Guid CategoryId, string Category,
    Guid OrganiserId, EventType Type, string? Venue, string? MeetingLink, DateTimeOffset StartsAt,
    DateTimeOffset EndsAt, DateTimeOffset RegistrationClosesAt, int Capacity, int Confirmed, int AvailableSeats, EventStatus Status, Guid? MyBookingId, BookingStatus? MyBookingStatus);
public sealed record BookingReceipt(Guid Id, Guid EventId, Guid ParticipantId, BookingStatus Status, AttendanceStatus Attendance);
public sealed class BookingRow
{
    public Guid Id { get; init; }
    public Guid EventId { get; init; }
    public Guid ParticipantId { get; init; }
    public required string EventTitle { get; init; }
    public required string Participant { get; init; }
    public required string Email { get; init; }
    public BookingStatus Status { get; init; }
    public AttendanceStatus Attendance { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? CancelledAt { get; init; }
}
public sealed record NotificationView(Guid Id, Guid? EventId, string Kind, string Message, DateTimeOffset CreatedAt, DateTimeOffset? ReadAt);
public sealed record AttendanceInput([Required] AttendanceStatus? Attendance);
public sealed record SettingsInput([Range(1, 168)] int ReminderLeadHours);
public sealed record AttendanceSummary(int Confirmed, int Present, int Absent, int Unmarked);
public sealed record ProfileInput([Required, StringLength(100)] string DisplayName);
public sealed record RoleInput([Required] string Role);
public sealed class ActiveInput { public required bool IsActive { get; init; } }
public sealed record UserView(Guid Id, string Email, string DisplayName, bool IsActive, List<string> Roles);
public sealed record EmailInput([Required, EmailAddress, StringLength(256)] string Email);
public sealed record ResetInput([Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(4096)] string Token, [Required, StringLength(128, MinimumLength = 12)] string NewPassword);
public sealed record UnreadCount(int Count);
public sealed record ReminderResult(int Created);
