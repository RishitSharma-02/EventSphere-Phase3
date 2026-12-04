using EventHub.Domain.Entities;
using EventHub.Domain.Enums;

namespace EventHub.Application.Operations;

public static class EventRules
{
    public static bool Open(Event e, DateTimeOffset now) =>
        e.Status == EventStatus.Published && now < e.StartsAt && now < e.RegistrationClosesAt;

    public static void Apply(Event e, EventInput input, DateTimeOffset now, int confirmed)
    {
        if (e.Status is not (EventStatus.Draft or EventStatus.Published) || e.Status == EventStatus.Published && now >= e.StartsAt)
            throw RuleException.Conflict("This event can no longer be edited.");
        if (input.StartsAt <= now || input.EndsAt <= input.StartsAt || input.RegistrationClosesAt > input.StartsAt ||
            input.RegistrationClosesAt == default || e.Status == EventStatus.Draft && input.RegistrationClosesAt <= now)
            throw RuleException.Invalid("Check the start, end and registration deadline.");
        if (input.Capacity < 1) throw RuleException.Invalid("Capacity must be positive.");
        if (input.Capacity < confirmed) throw RuleException.Conflict("Capacity cannot be below confirmed registrations.");
        if (input.Type == EventType.Online && (!Uri.TryCreate(input.MeetingLink, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo)))
            throw RuleException.Invalid("Online events require an absolute HTTPS meeting URL.");
        if (input.Type == EventType.Offline && string.IsNullOrWhiteSpace(input.Venue))
            throw RuleException.Invalid("Offline events require a venue.");
        e.Title = input.Title.Trim();
        e.Description = input.Description.Trim();
        e.CategoryId = input.CategoryId;
        e.Type = input.Type;
        e.MeetingLink = e.Type == EventType.Online ? input.MeetingLink!.Trim() : null;
        e.Venue = e.Type == EventType.Offline ? input.Venue!.Trim() : null;
        e.StartsAt = input.StartsAt.ToUniversalTime();
        e.EndsAt = input.EndsAt.ToUniversalTime();
        e.RegistrationClosesAt = input.RegistrationClosesAt.ToUniversalTime();
        e.Capacity = input.Capacity;
        e.UpdatedAt = now;
    }

    public static void Transition(Event e, EventStatus next, DateTimeOffset now)
    {
        bool valid = (e.Status, next) switch
        {
            (EventStatus.Draft, EventStatus.Published) => now < e.RegistrationClosesAt && now < e.StartsAt,
            (EventStatus.Published, EventStatus.Completed) => now >= e.EndsAt,
            (EventStatus.Published, EventStatus.Cancelled) => now < e.EndsAt,
            _ => false
        };
        if (!valid) throw RuleException.Conflict("Invalid transition for this event status or time.");
        e.Status = next;
        e.UpdatedAt = now;
    }
}
