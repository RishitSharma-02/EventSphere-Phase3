using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/notifications")]
public sealed class NotificationsController(Inbox inbox) : OperationsController
{
    [HttpGet]
    public Task<Page<NotificationView>> List([FromQuery] PageQuery q, [FromQuery] bool unread, CancellationToken ct) => inbox.List(Caller.Id, unread, q, ct);
    [HttpGet("unread-count")]
    public async Task<UnreadCount> Count(CancellationToken ct) => new(await inbox.Unread(Caller.Id, ct));
    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Read(Guid id, CancellationToken ct)
    {
        await inbox.Mark(Caller.Id, id, ct);
        return NoContent();
    }
    [HttpPost("read-all")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> ReadAll(CancellationToken ct)
    {
        await inbox.Mark(Caller.Id, null, ct);
        return NoContent();
    }
}
