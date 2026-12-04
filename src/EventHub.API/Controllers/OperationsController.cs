using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController, Authorize, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public abstract class OperationsController : ControllerBase
{
    protected const string Managers = Roles.SuperAdmin + "," + Roles.Organiser;
    protected Actor Caller => new(Guid.Parse(User.FindFirst("sub")!.Value), User.FindFirst("role")!.Value);
}
