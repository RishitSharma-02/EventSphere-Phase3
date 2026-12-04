using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

public sealed class Catalogue(EventHubDbContext db, TimeProvider clock)
{
    public Task<Page<CategoryView>> Categories(PageQuery q, CancellationToken ct) =>
        db.Categories.Where(c => q.Search == null || c.Name.Contains(q.Search)).OrderBy(c => c.Name).ThenBy(c => c.Id)
            .Select(c => new CategoryView(c.Id, c.Name)).ReadPage(q, ct);
    public async Task<CategoryView> SaveCategory(Guid? id, CategoryInput input, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Settings.FromSqlRaw("SELECT * FROM Settings WITH (UPDLOCK,HOLDLOCK) WHERE Id=1").SingleAsync(ct);
        var category = id.HasValue ? await db.Categories.FindAsync([id.Value], ct) ?? throw RuleException.Missing() : new Category { Id = Guid.NewGuid(), Name = "" };
        var name = input.Name.Trim();
        if (await db.Categories.AnyAsync(c => c.Id != category.Id && EF.Functions.Collate(c.Name, "Latin1_General_100_CI_AS") == name, ct))
            throw RuleException.Conflict("Category name already exists.");
        category.Name = name;
        if (!id.HasValue) db.Add(category);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new(category.Id, category.Name);
    }
    public async Task DeleteCategory(Guid id, CancellationToken ct)
    {
        var c = await db.Categories.FindAsync([id], ct) ?? throw RuleException.Missing();
        if (await db.Events.AnyAsync(e => e.CategoryId == id, ct)) throw RuleException.Conflict("Category is used by an event.");
        db.Remove(c);
        await db.SaveChangesAsync(ct);
    }
    public async Task<EventView> Get(Actor actor, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var visible = db.Events.Where(e => e.Id == id && (actor.Admin || actor.Role == Roles.Organiser && e.OrganiserId == actor.Id ||
            e.Status == EventStatus.Published && e.EndsAt > now || db.Bookings.Any(b => b.EventId == id && b.ParticipantId == actor.Id)));
        return await Project(visible, actor, true).SingleOrDefaultAsync(ct) ?? throw RuleException.Missing();
    }
    public Task<Page<EventView>> List(Actor actor, EventQuery q, bool managed, CancellationToken ct)
    {
        var rows = db.Events.AsQueryable();
        var now = clock.GetUtcNow();
        if (!managed) rows = rows.Where(e => e.Status == EventStatus.Published && e.EndsAt > now);
        else if (!actor.Admin) rows = rows.Where(e => e.OrganiserId == actor.Id);
        if (q.CategoryId.HasValue) rows = rows.Where(e => e.CategoryId == q.CategoryId);
        if (q.Type.HasValue) rows = rows.Where(e => e.Type == q.Type);
        if (q.Status.HasValue) rows = rows.Where(e => e.Status == q.Status);
        if (q.From.HasValue) rows = rows.Where(e => e.StartsAt >= q.From);
        if (q.Until.HasValue) rows = rows.Where(e => e.StartsAt < q.Until);
        if (q.Search != null) rows = rows.Where(e => e.Title.Contains(q.Search) || e.Description.Contains(q.Search));
        var ordered = q.Sort switch
        {
            "title" => rows.OrderBy(e => e.Title).ThenBy(e => e.Id),
            "start-desc" => rows.OrderByDescending(e => e.StartsAt).ThenBy(e => e.Id),
            _ => rows.OrderBy(e => e.StartsAt).ThenBy(e => e.Id)
        };
        return Project(ordered, actor, false).ReadPage(q, ct);
    }
    private IQueryable<EventView> Project(IQueryable<Event> rows, Actor a, bool details)
    {
        var now = clock.GetUtcNow();
        var mine = db.Bookings.Where(b => b.ParticipantId == a.Id && b.Status != BookingStatus.Cancelled);
        return from e in rows
               let count = db.Bookings.Count(b => b.EventId == e.Id && b.Status == BookingStatus.Confirmed)
               let link = details && (a.Admin || a.Role == Roles.Organiser && e.OrganiserId == a.Id ||
                   e.Status == EventStatus.Published && e.EndsAt > now && db.Bookings.Any(b => b.EventId == e.Id && b.ParticipantId == a.Id && b.Status == BookingStatus.Confirmed))
               select new EventView(e.Id, e.Title, e.Description, e.CategoryId, db.Categories.Where(c => c.Id == e.CategoryId).Select(c => c.Name).First(),
                   e.OrganiserId, e.Type, e.Venue, link ? e.MeetingLink : null, e.StartsAt, e.EndsAt, e.RegistrationClosesAt, e.Capacity, count, e.Capacity - count, e.Status,
                   mine.Where(b => b.EventId == e.Id).Select(b => (Guid?)b.Id).FirstOrDefault(), mine.Where(b => b.EventId == e.Id).Select(b => (BookingStatus?)b.Status).FirstOrDefault());
    }
}
