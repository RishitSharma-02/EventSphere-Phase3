using System.Globalization;
using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

public sealed record Trend(DateTime Day, int Registrations);
public sealed record CategoryTotal(string Category, int Events);
public sealed record Activity(string Kind, string Message, DateTimeOffset CreatedAt);
public sealed record AdminReport(int TotalUsers, int TotalOrganisers, int TotalParticipants, int TotalEvents, int UpcomingEvents, int PublishedEvents,
    int TotalRegistrations, int Confirmed, int Waitlisted, int Cancelled, List<Trend> BookingTrends, List<CategoryTotal> CategoryDistribution, List<Activity> RecentActivity);
public sealed record OrganiserReport(int TotalOwnedEvents, int UpcomingEvents, int ConfirmedBookings, int WaitlistedParticipants, long AvailableSeats,
    long UpcomingCapacity, double CapacityUtilizationPercent, AttendanceSummary Attendance, List<BookingRow> RecentRegistrations);
public sealed record UpcomingBooking(Guid BookingId, Guid EventId, string Title, DateTimeOffset StartsAt, BookingStatus Status);
public sealed record ParticipantReport(int ConfirmedBookings, int WaitlistedBookings, int CancelledBookings, List<UpcomingBooking> UpcomingBookedEvents, List<NotificationView> RecentNotifications);
public sealed record EventReport(Guid Id, string Title, int Capacity, int AvailableSeats, int Confirmed, int Waitlisted, int Cancelled, AttendanceSummary Attendance);

public sealed class Reports(EventHubDbContext db, BookingQueries bookings, Inbox inbox, TimeProvider clock)
{
    public async Task<AdminReport> Admin(CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var since = new DateTimeOffset(now.UtcDateTime.Date.AddDays(-29), TimeSpan.Zero);
        var roles = await (from ur in db.UserRoles
                           join r in db.Roles on ur.RoleId equals r.Id
                           group ur by r.Name into g
                           select new { Role = g.Key!, Count = g.Count() }).ToDictionaryAsync(x => x.Role, x => x.Count, ct);
        var events = db.Events;
        var counts = await Counts(db.Bookings, ct);
        var trends = await db.Database.SqlQuery<Trend>($"""
            SELECT CONVERT(date, SWITCHOFFSET([CreatedAt], '+00:00')) AS [Day], COUNT(*) AS [Registrations]
            FROM [Bookings] WHERE [CreatedAt] >= {since}
            GROUP BY CONVERT(date, SWITCHOFFSET([CreatedAt], '+00:00'))
            """).OrderBy(x => x.Day).ToListAsync(ct);
        var categories = await db.Categories.OrderBy(c => c.Name)
            .Select(c => new CategoryTotal(c.Name, events.Count(e => e.CategoryId == c.Id))).ToListAsync(ct);
        var recent = await db.Notifications.OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Id).Take(15)
            .Select(n => new Activity(n.Kind, n.Message, n.CreatedAt)).ToListAsync(ct);
        return new(await db.Users.CountAsync(ct), roles.GetValueOrDefault(Roles.Organiser), roles.GetValueOrDefault(Roles.Participant),
            await events.CountAsync(ct), await events.CountAsync(e => e.Status == EventStatus.Published && e.StartsAt > now, ct),
            await events.CountAsync(e => e.Status == EventStatus.Published, ct), counts.Values.Sum(), counts.GetValueOrDefault(BookingStatus.Confirmed),
            counts.GetValueOrDefault(BookingStatus.Waitlisted), counts.GetValueOrDefault(BookingStatus.Cancelled), trends, categories, recent);
    }
    public async Task<OrganiserReport> Organiser(Actor a, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var owned = db.Events.Where(e => e.OrganiserId == a.Id);
        var upcoming = owned.Where(e => e.Status == EventStatus.Published && e.StartsAt > now);
        var rows = db.Bookings.Where(b => owned.Any(e => e.Id == b.EventId));
        var counts = await Counts(rows, ct);
        var cap = await upcoming.SumAsync(e => (long)e.Capacity, ct);
        var used = await rows.LongCountAsync(b => b.Status == BookingStatus.Confirmed && upcoming.Any(e => e.Id == b.EventId), ct);
        var marks = await rows.Where(b => b.Status == BookingStatus.Confirmed).GroupBy(b => b.Attendance)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, ct);
        var recent = await bookings.Rows(a, new(), null, false).OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id).Take(10).ToListAsync(ct);
        return new(await owned.CountAsync(ct), await upcoming.CountAsync(ct), counts.GetValueOrDefault(BookingStatus.Confirmed),
            counts.GetValueOrDefault(BookingStatus.Waitlisted), cap - used, cap, cap == 0 ? 0 : Math.Round(100d * used / cap, 2),
            new(marks.Values.Sum(), marks.GetValueOrDefault(AttendanceStatus.Present), marks.GetValueOrDefault(AttendanceStatus.Absent),
                marks.GetValueOrDefault(AttendanceStatus.Unmarked)), recent);
    }
    public async Task<ParticipantReport> Participant(Actor a, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var rows = db.Bookings.Where(b => b.ParticipantId == a.Id);
        var counts = await Counts(rows, ct);
        var upcoming = await (from b in rows
                              join e in db.Events on b.EventId equals e.Id
                              where e.Status == EventStatus.Published && e.StartsAt > now && b.Status != BookingStatus.Cancelled
                              orderby e.StartsAt, b.Id
                              select new UpcomingBooking(b.Id, e.Id, e.Title, e.StartsAt, b.Status)).Take(20).ToListAsync(ct);
        return new(counts.GetValueOrDefault(BookingStatus.Confirmed), counts.GetValueOrDefault(BookingStatus.Waitlisted),
            counts.GetValueOrDefault(BookingStatus.Cancelled), upcoming, await inbox.For(a.Id).Take(10).ToListAsync(ct));
    }
    public async Task<EventReport> ForEvent(Actor a, Guid id, CancellationToken ct)
    {
        var attendance = await bookings.Attendance(a, id, ct);
        var e = await db.Events.AsNoTracking().SingleAsync(e => e.Id == id, ct);
        var counts = await Counts(db.Bookings.Where(b => b.EventId == id), ct);
        return new(id, e.Title, e.Capacity, e.Capacity - attendance.Confirmed, attendance.Confirmed, counts.GetValueOrDefault(BookingStatus.Waitlisted),
            counts.GetValueOrDefault(BookingStatus.Cancelled), attendance);
    }
    private static Task<Dictionary<BookingStatus, int>> Counts(IQueryable<EventHub.Domain.Entities.Booking> rows, CancellationToken ct) =>
        rows.GroupBy(b => b.Status).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, ct);

    public async Task Export(Actor a, Guid? id, bool attendance, TextWriter writer, CancellationToken ct)
    {
        var rows = bookings.Rows(a, new(), id, false);
        if (attendance) rows = rows.Where(b => b.Status == BookingStatus.Confirmed);
        await writer.WriteLineAsync("BookingId,EventId,Event,Participant,Email,Status,Attendance,RegisteredAt");
        await foreach (var b in rows.AsAsyncEnumerable().WithCancellation(ct))
            await writer.WriteLineAsync(string.Join(",", b.Id, b.EventId, Cell(b.EventTitle), Cell(b.Participant), Cell(b.Email), b.Status, b.Attendance,
                b.CreatedAt.ToString("O", CultureInfo.InvariantCulture)));
    }
    private static string Cell(string s)
    {
        if (s.TrimStart().FirstOrDefault() is '=' or '+' or '-' or '@' || s.StartsWith('\t') || s.StartsWith('\r')) s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
}
