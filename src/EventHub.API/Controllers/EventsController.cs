using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/events")]
public sealed class EventsController(Catalogue catalogue, EventWorkflow events) : OperationsController
{
    [HttpGet]
    public Task<Page<EventView>> List([FromQuery] EventQuery q, CancellationToken ct) => catalogue.List(Caller, q, false, ct);
    [HttpGet("managed"), Authorize(Roles = Managers)]
    public Task<Page<EventView>> Managed([FromQuery] EventQuery q, CancellationToken ct) => catalogue.List(Caller, q, true, ct);
    [HttpGet("{id:guid}")]
    public Task<EventView> Get(Guid id, CancellationToken ct) => catalogue.Get(Caller, id, ct);
    [HttpPost, Authorize(Roles = Managers)]
    [ProducesResponseType<EventView>(201)]
    public async Task<ActionResult<EventView>> Create(EventInput input, CancellationToken ct)
    {
        var id = await events.Create(Caller, input, ct);
        return CreatedAtAction(nameof(Get), new { id }, await catalogue.Get(Caller, id, ct));
    }
    [HttpPut("{id:guid}"), Authorize(Roles = Managers)]
    public async Task<EventView> Edit(Guid id, EventInput input, CancellationToken ct) =>
        await catalogue.Get(Caller, await events.Edit(Caller, id, input, ct), ct);
    [HttpDelete("{id:guid}"), Authorize(Roles = Managers)]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await events.Delete(Caller, id, ct);
        return NoContent();
    }
    [HttpPost("{id:guid}/publish"), Authorize(Roles = Managers)]
    public async Task<EventView> Publish(Guid id, CancellationToken ct) =>
        await catalogue.Get(Caller, await events.Change(Caller, id, EventStatus.Published, ct), ct);
    [HttpPost("{id:guid}/cancel"), Authorize(Roles = Managers)]
    public async Task<EventView> Cancel(Guid id, CancellationToken ct) =>
        await catalogue.Get(Caller, await events.Change(Caller, id, EventStatus.Cancelled, ct), ct);
    [HttpPost("{id:guid}/complete"), Authorize(Roles = Managers)]
    public async Task<EventView> Complete(Guid id, CancellationToken ct) =>
        await catalogue.Get(Caller, await events.Change(Caller, id, EventStatus.Completed, ct), ct);
}
