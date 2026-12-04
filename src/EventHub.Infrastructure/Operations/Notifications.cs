using EventHub.Application.Operations;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EventHub.Infrastructure.Operations;

public sealed class Inbox(EventHubDbContext db, TimeProvider clock)
{
    internal IQueryable<NotificationView> For(Guid id, bool unread = false) => db.Notifications.Where(n => n.RecipientId == id && (!unread || n.ReadAt == null))
        .OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Id).Select(n => new NotificationView(n.Id, n.EventId, n.Kind, n.Message, n.CreatedAt, n.ReadAt));
    public Task<Page<NotificationView>> List(Guid id, bool unread, PageQuery q, CancellationToken ct) => For(id, unread).ReadPage(q, ct);
    public Task<int> Unread(Guid id, CancellationToken ct) => db.Notifications.CountAsync(n => n.RecipientId == id && n.ReadAt == null, ct);
    public async Task Mark(Guid user, Guid? id, CancellationToken ct)
    {
        var rows = db.Notifications.Where(n => n.RecipientId == user);
        if (id.HasValue)
        {
            rows = rows.Where(n => n.Id == id);
            if (!await rows.AnyAsync(ct)) throw RuleException.Missing();
        }
        var now = clock.GetUtcNow();
        await rows.Where(n => n.ReadAt == null).ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, (DateTimeOffset?)now), ct);
    }
}
public sealed class Reminders(EventHubDbContext db, IEventLedger ledger, TimeProvider clock)
{
    public async Task<int> Run(CancellationToken ct)
    {
        var hours = await db.Settings.Select(s => s.ReminderLeadHours).SingleAsync(ct);
        var now = clock.GetUtcNow();
        var until = now.AddHours(hours);
        var pending = db.Bookings.Where(b => b.Status == BookingStatus.Confirmed && db.Users.Any(u => u.Id == b.ParticipantId && u.IsActive)
            && !db.Notifications.Any(n => n.ReminderBookingId == b.Id));
        var ids = await db.Events.Where(e => e.Status == EventStatus.Published && e.StartsAt > now && e.StartsAt <= until && pending.Any(b => b.EventId == e.Id))
            .OrderBy(e => e.StartsAt).ThenBy(e => e.Id).Select(e => e.Id).Take(100).ToListAsync(ct);
        int count = 0;
        foreach (var id in ids)
            count += await ledger.LockedAsync(id, async e =>
            {
                var current = clock.GetUtcNow();
                if (e.Status != EventStatus.Published || e.StartsAt <= current || e.StartsAt > current.AddHours(hours)) return 0;
                var bookings = await pending.Where(b => b.EventId == id).Select(b => new { b.Id, b.ParticipantId }).ToListAsync(ct);
                foreach (var b in bookings)
                    db.Add(new Notification
                    {
                        EventId = id,
                        RecipientId = b.ParticipantId,
                        ReminderBookingId = b.Id,
                        Kind = "EventReminder",
                        Message = $"Upcoming event: {e.Title}. Starts {e.StartsAt:u}."
                    });
                return bookings.Count;
            }, ct);
        return count;
    }
}
public sealed class ReminderWorker(IServiceScopeFactory scopes, ILogger<ReminderWorker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(ct))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<Reminders>().Run(ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested) { log.LogError(ex, "Reminder scan failed; outstanding bookings are retried on the next tick."); }
        }
    }
}
