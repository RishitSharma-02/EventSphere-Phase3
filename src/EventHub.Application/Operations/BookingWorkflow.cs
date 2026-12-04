using EventHub.Domain.Constants;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;

namespace EventHub.Application.Operations;

public sealed class BookingWorkflow(IEventLedger ledger, TimeProvider clock)
{
    public Task<BookingReceipt> Register(Actor actor, Guid eventId, Guid user, Guid? key, CancellationToken ct) =>
        ledger.LockedAsync(eventId, async e =>
        {
            if (actor.Id != user || actor.Role != Roles.Participant) actor.RequireManager(e.OrganiserId);
            if (key.HasValue && await ledger.ReplayAsync(eventId, user, key.Value, ct) is { } prior) return Receipt(prior);
            var now = clock.GetUtcNow();
            if (!EventRules.Open(e, now)) throw RuleException.Conflict("Registration is closed.");
            if (!await ledger.MemberAsync(user, Roles.Participant, ct)) throw RuleException.Invalid("An active participant is required.");
            if (await ledger.ActiveAsync(eventId, user, ct) is { } active)
            {
                if (key.HasValue && key != active.RequestId) throw RuleException.Conflict("A booking is already active.");
                return Receipt(active);
            }
            bool available = await ledger.ConfirmedAsync(eventId, ct) < e.Capacity;
            var b = new Booking
            {
                Id = Guid.NewGuid(),
                EventId = e.Id,
                ParticipantId = user,
                RequestId = key,
                CreatedAt = await ledger.EnqueueTimeAsync(eventId, now, ct),
                Status = available ? BookingStatus.Confirmed : BookingStatus.Waitlisted
            };
            ledger.Add(b);
            ledger.Notify(b, e, b.Status.ToString(), available ? "Booking confirmed" : "Added to waitlist");
            return Receipt(b);
        }, ct);

    public Task<BookingReceipt> Cancel(Actor actor, Guid eventId, Guid id, CancellationToken ct) =>
        ledger.LockedAsync(eventId, async e =>
        {
            var b = await ledger.FindAsync(eventId, id, ct);
            if (b.ParticipantId != actor.Id) actor.RequireManager(e.OrganiserId);
            if (b.Status == BookingStatus.Cancelled) return Receipt(b);
            var now = clock.GetUtcNow();
            if (e.Status != EventStatus.Published || now >= e.StartsAt) throw RuleException.Conflict("Cancellation has closed.");
            var released = b.Status == BookingStatus.Confirmed;
            var count = await ledger.ConfirmedAsync(e.Id, ct);
            Close(b, now);
            ledger.Notify(b, e, "BookingCancelled", "Booking cancelled");
            if (released) await FillSeats(e, count - 1, now, ct);
            return Receipt(b);
        }, ct);

    public async Task FillSeats(Event e, int confirmed, DateTimeOffset now, CancellationToken ct)
    {
        if (!EventRules.Open(e, now) || confirmed >= e.Capacity) return;
        foreach (var b in await ledger.ActiveRowsAsync(e.Id, true, ct))
        {
            if (!await ledger.MemberAsync(b.ParticipantId, Roles.Participant, ct))
            {
                Close(b, now);
                ledger.Notify(b, e, "BookingCancelled", "Waitlist entry closed because the account is ineligible");
                continue;
            }
            b.Status = BookingStatus.Confirmed;
            ledger.Notify(b, e, "WaitlistPromoted", "A seat is available. Your booking is confirmed");
            if (++confirmed == e.Capacity) break;
        }
    }

    public Task<BookingReceipt> Mark(Actor actor, Guid eventId, Guid id, AttendanceStatus value, CancellationToken ct) =>
        ledger.LockedAsync(eventId, async e =>
        {
            actor.RequireManager(e.OrganiserId);
            var b = await ledger.FindAsync(eventId, id, ct);
            if (b.Status != BookingStatus.Confirmed || e.Status is not (EventStatus.Published or EventStatus.Completed) || clock.GetUtcNow() < e.StartsAt)
                throw RuleException.Conflict("Attendance requires a confirmed booking and an event that has started.");
            b.Attendance = value;
            return Receipt(b);
        }, ct);
    internal static void Close(Booking b, DateTimeOffset now)
    {
        b.Status = BookingStatus.Cancelled;
        b.CancelledAt = now;
    }
    private static BookingReceipt Receipt(Booking b) => new(b.Id, b.EventId, b.ParticipantId, b.Status, b.Attendance);
}
