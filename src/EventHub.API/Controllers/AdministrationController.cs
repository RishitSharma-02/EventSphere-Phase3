using EventHub.Application.Authentication;
using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/admin"), Authorize(Roles = Roles.SuperAdmin)]
public sealed class AdministrationController(AccountAdministration accounts, Reminders reminders) : OperationsController
{
    [HttpGet("users")]
    public Task<Page<UserView>> Users([FromQuery] UserQuery q, CancellationToken ct) => accounts.List(q, ct);
    [HttpPost("organisers")]
    [ProducesResponseType<UserView>(201)]
    public async Task<ActionResult<UserView>> Create(RegisterRequest input, CancellationToken ct) => StatusCode(201, await accounts.CreateOrganiser(input, ct));
    [HttpPut("users/{id:guid}/role")]
    public Task<UserView> Role(Guid id, RoleInput input, CancellationToken ct) => accounts.Change(Caller, id, input.Role, null, ct);
    [HttpPut("users/{id:guid}/active")]
    public Task<UserView> Active(Guid id, ActiveInput input, CancellationToken ct) => accounts.Change(Caller, id, null, input.IsActive, ct);
    [HttpGet("settings")]
    public Task<SettingsInput> Settings(CancellationToken ct) => accounts.Settings(ct);
    [HttpPut("settings")]
    public Task<SettingsInput> Update(SettingsInput input, CancellationToken ct) => accounts.Settings(input, ct);
    [HttpPost("reminders/run")]
    public async Task<ReminderResult> Run(CancellationToken ct) => new(await reminders.Run(ct));
}
