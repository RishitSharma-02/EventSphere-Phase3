using EventHub.Application.Operations;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

internal sealed class EventLedger(EventHubDbContext db) : IEventLedger
{
    public async Task<T> LockedAsync<T>(Guid id, Func<Event, Task<T>> action, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // All writers take the same primary-key lock before reading capacity or the queue.
        var e = await db.Events.FromSqlInterpolated($"SELECT * FROM [Events] WITH (UPDLOCK,HOLDLOCK,INDEX([PK_Events])) WHERE [Id]={id}")
            .SingleOrDefaultAsync(ct) ?? throw RuleException.Missing();
        var result = await action(e);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return result;
    }
    public Task<bool> MemberAsync(Guid id, string role, CancellationToken ct) =>
        (from u in db.Users
         join ur in db.UserRoles on u.Id equals ur.UserId
         join r in db.Roles on ur.RoleId equals r.Id
         where u.Id == id && u.IsActive && r.Name == role
         select u.Id).AnyAsync(ct);
    public Task<bool> CategoryAsync(Guid id, CancellationToken ct) => db.Categories.AnyAsync(c => c.Id == id, ct);
    public Task<int> ConfirmedAsync(Guid id, CancellationToken ct) => db.Bookings.CountAsync(b => b.EventId == id && b.Status == BookingStatus.Confirmed, ct);
    public Task<Booking?> ActiveAsync(Guid id, Guid user, CancellationToken ct) => db.Bookings.SingleOrDefaultAsync(b => b.EventId == id && b.ParticipantId == user && b.Status != BookingStatus.Cancelled, ct);
    public Task<Booking?> ReplayAsync(Guid id, Guid user, Guid key, CancellationToken ct) => db.Bookings.SingleOrDefaultAsync(b => b.EventId == id && b.ParticipantId == user && b.RequestId == key, ct);
    public async Task<Booking> FindAsync(Guid eventId, Guid bookingId, CancellationToken ct) =>
        await db.Bookings.SingleOrDefaultAsync(b => b.EventId == eventId && b.Id == bookingId, ct) ?? throw RuleException.Missing();
    public Task<List<Booking>> ActiveRowsAsync(Guid eventId, bool waitingOnly, CancellationToken ct) =>
        db.Bookings.Where(b => b.EventId == eventId && b.Status != BookingStatus.Cancelled && (!waitingOnly || b.Status == BookingStatus.Waitlisted))
            .OrderBy(b => b.CreatedAt).ThenBy(b => b.Id).ToListAsync(ct);
    public Task<bool> HasHistoryAsync(Guid eventId, CancellationToken ct) => db.Bookings.AnyAsync(b => b.EventId == eventId, ct);
    public async Task<DateTimeOffset> EnqueueTimeAsync(Guid id, DateTimeOffset now, CancellationToken ct)
    {
        var last = await db.Bookings.Where(b => b.EventId == id).MaxAsync(b => (DateTimeOffset?)b.CreatedAt, ct);
        return last >= now ? last.Value.AddTicks(1) : now;
    }
    public async Task<Guid> CreateAsync(Event e, CancellationToken ct)
    {
        db.Events.Add(e);
        await db.SaveChangesAsync(ct);
        return e.Id;
    }
    public void Delete(Event e) => db.Events.Remove(e);
    public void Add(Booking b) => db.Bookings.Add(b);
    public void Notify(Booking b, Event e, string kind, string message) => db.Notifications.Add(new Notification
    { RecipientId = b.ParticipantId, EventId = e.Id, Kind = kind, Message = $"{message}: {e.Title}." });
}
