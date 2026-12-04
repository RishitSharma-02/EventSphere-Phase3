using Microsoft.AspNetCore.RateLimiting;
using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/auth")]
public sealed class RecoveryController(PasswordRecovery recovery, AccountAdministration accounts) : OperationsController
{
    [HttpPost("forgot-password"), AllowAnonymous, EnableRateLimiting("recovery")]
    [ProducesResponseType(202), ProducesResponseType(429), ProducesResponseType(503)]
    public async Task<IActionResult> RequestReset(EmailInput input, CancellationToken ct)
    {
        await recovery.Request(input, ct);
        return Accepted();
    }
    [HttpPost("reset-password"), AllowAnonymous, EnableRateLimiting("recovery")]
    [ProducesResponseType(204), ProducesResponseType(400), ProducesResponseType(429)]
    public async Task<IActionResult> Confirm(ResetInput input)
    {
        await recovery.Confirm(input);
        return NoContent();
    }
    [HttpPut("profile")]
    public Task<UserView> Profile(ProfileInput input) => accounts.Profile(Caller.Id, input);
}
