using EventHub.Domain.Constants;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;

namespace EventHub.Application.Operations;

public sealed class EventWorkflow(IEventLedger ledger, BookingWorkflow bookings, TimeProvider clock)
{
    public async Task<Guid> Create(Actor actor, EventInput input, CancellationToken ct)
    {
        var owner = input.OrganiserId ?? actor.Id;
        actor.RequireManager(owner);
        if (!await ledger.MemberAsync(owner, Roles.Organiser, ct)) throw RuleException.Invalid("Select an active organiser.");
        await CheckCategory(input.CategoryId, ct);
        var e = new Event { Id = Guid.NewGuid(), OrganiserId = owner, Title = "", Description = "" };
        EventRules.Apply(e, input, clock.GetUtcNow(), 0);
        return await ledger.CreateAsync(e, ct);
    }
    public Task<Guid> Edit(Actor actor, Guid id, EventInput input, CancellationToken ct) =>
        ledger.LockedAsync(id, async e =>
        {
            actor.RequireManager(e.OrganiserId);
            if (input.OrganiserId.HasValue && input.OrganiserId != e.OrganiserId) throw RuleException.Invalid("Ownership is fixed.");
            await CheckCategory(input.CategoryId, ct);
            var count = await ledger.ConfirmedAsync(id, ct);
            var now = clock.GetUtcNow();
            EventRules.Apply(e, input, now, count);
            await bookings.FillSeats(e, count, now, ct);
            return id;
        }, ct);
    public Task<Guid> Delete(Actor actor, Guid id, CancellationToken ct) =>
        ledger.LockedAsync(id, async e =>
        {
            actor.RequireManager(e.OrganiserId);
            if (e.Status != EventStatus.Draft || await ledger.HasHistoryAsync(id, ct)) throw RuleException.Conflict("Only empty drafts can be deleted.");
            ledger.Delete(e);
            return id;
        }, ct);
    public Task<Guid> Change(Actor actor, Guid id, EventStatus next, CancellationToken ct) =>
        ledger.LockedAsync(id, async e =>
        {
            actor.RequireManager(e.OrganiserId);
            var now = clock.GetUtcNow();
            EventRules.Transition(e, next, now);
            if (next == EventStatus.Cancelled)
                foreach (var b in await ledger.ActiveRowsAsync(id, false, ct))
                {
                    BookingWorkflow.Close(b, now);
                    ledger.Notify(b, e, "EventCancelled", "Event cancelled. Registration closed");
                }
            return id;
        }, ct);
    private async Task CheckCategory(Guid id, CancellationToken ct)
    {
        if (!await ledger.CategoryAsync(id, ct)) throw RuleException.Invalid("Select an existing category.");
    }
}
