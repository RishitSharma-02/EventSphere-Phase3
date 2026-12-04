using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

public sealed class BookingQueries(EventHubDbContext db)
{
    public async Task RequireOwner(Actor a, Guid id, CancellationToken ct)
    {
        var owner = await db.Events.Where(e => e.Id == id).Select(e => (Guid?)e.OrganiserId).SingleOrDefaultAsync(ct);
        a.RequireManager(owner ?? throw RuleException.Missing());
    }
    internal IQueryable<BookingRow> Rows(Actor a, BookingQuery q, Guid? eventId, bool personal)
    {
        var data = from b in db.Bookings
                   join e in db.Events on b.EventId equals e.Id
                   join u in db.Users on b.ParticipantId equals u.Id
                   where personal ? b.ParticipantId == a.Id : a.Admin || e.OrganiserId == a.Id
                   select new { b, e, u };
        if (eventId.HasValue) data = data.Where(x => x.e.Id == eventId);
        if (q.EventId.HasValue) data = data.Where(x => x.e.Id == q.EventId);
        if (q.Status.HasValue) data = data.Where(x => x.b.Status == q.Status);
        if (q.Attendance.HasValue) data = data.Where(x => x.b.Attendance == q.Attendance);
        if (q.Search != null) data = data.Where(x => x.e.Title.Contains(q.Search) || x.u.Email!.Contains(q.Search) || x.u.DisplayName.Contains(q.Search));
        return data.OrderBy(x => x.b.CreatedAt).ThenBy(x => x.b.Id).Select(x => new BookingRow
        {
            Id = x.b.Id,
            EventId = x.e.Id,
            EventTitle = x.e.Title,
            ParticipantId = x.u.Id,
            Participant = x.u.DisplayName,
            Email = x.u.Email!,
            Status = x.b.Status,
            Attendance = x.b.Attendance,
            CreatedAt = x.b.CreatedAt,
            CancelledAt = x.b.CancelledAt
        });
    }
    public async Task<Page<BookingRow>> List(Actor a, BookingQuery q, Guid? eventId, bool personal, CancellationToken ct)
    {
        if (eventId.HasValue && !personal) await RequireOwner(a, eventId.Value, ct);
        return await Rows(a, q, eventId, personal).ReadPage(q, ct);
    }
    public async Task<BookingRow> Get(Actor a, Guid id, CancellationToken ct) =>
        await Rows(a, new(), null, a.Role == Roles.Participant).SingleOrDefaultAsync(b => b.Id == id, ct) ?? throw RuleException.Missing();
    public async Task<AttendanceSummary> Attendance(Actor a, Guid id, CancellationToken ct)
    {
        await RequireOwner(a, id, ct);
        var counts = await db.Bookings.Where(b => b.EventId == id && b.Status == BookingStatus.Confirmed).GroupBy(b => b.Attendance)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count, ct);
        return new(counts.Values.Sum(), counts.GetValueOrDefault(AttendanceStatus.Present), counts.GetValueOrDefault(AttendanceStatus.Absent),
            counts.GetValueOrDefault(AttendanceStatus.Unmarked));
    }
}
