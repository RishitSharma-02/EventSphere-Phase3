using EventHub.Application.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController, Route("api/auth"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(IAccountService accounts) : ControllerBase
{
    [AllowAnonymous, HttpPost("register")]
    [ProducesResponseType<AccountInfo>(201), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(409)]
    public async Task<ActionResult<AccountInfo>> Register(RegisterRequest input, CancellationToken token)
    {
        var profile = await accounts.RegisterAsync(input, token);
        return CreatedAtAction(nameof(Me), profile);
    }

    [AllowAnonymous, HttpPost("login")]
    [ProducesResponseType<LoginResponse>(200), ProducesResponseType<ValidationProblemDetails>(400), ProducesResponseType<ProblemDetails>(401)]
    public Task<LoginResponse> Login(LoginRequest input) => accounts.LoginAsync(input);

    [Authorize, HttpGet("me")]
    public Task<AccountInfo> Me() => accounts.GetAsync(CurrentUserId);

    [Authorize, HttpPost("logout"), ProducesResponseType(204)]
    public async Task<IActionResult> Logout()
    {
        await accounts.SignOutEverywhereAsync(CurrentUserId);
        return NoContent();
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirst("sub")!.Value);
}
