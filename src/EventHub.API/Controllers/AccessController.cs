using EventHub.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

// Small authorization checks used by the role-specific account entry routes.
[ApiController, ProducesResponseType(204), Route("api/access"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccessController : ControllerBase
{
    [HttpGet("admin"), Authorize(Roles = Roles.SuperAdmin)]
    public IActionResult Admin() => NoContent();

    [HttpGet("organiser"), Authorize(Roles = Roles.Organiser)]
    public IActionResult Organiser() => NoContent();

    [HttpGet("participant"), Authorize(Roles = Roles.Participant)]
    public IActionResult Participant() => NoContent();
}
