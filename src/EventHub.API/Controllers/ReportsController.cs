using System.Text;
using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api/reports")]
public sealed class ReportsController(Reports reports, BookingQueries queries) : OperationsController
{
    [HttpGet("admin"), Authorize(Roles = Roles.SuperAdmin)]
    public Task<AdminReport> Admin(CancellationToken ct) => reports.Admin(ct);
    [HttpGet("organiser"), Authorize(Roles = Roles.Organiser)]
    public Task<OrganiserReport> Organiser(CancellationToken ct) => reports.Organiser(Caller, ct);
    [HttpGet("participant"), Authorize(Roles = Roles.Participant)]
    public Task<ParticipantReport> Participant(CancellationToken ct) => reports.Participant(Caller, ct);
    [HttpGet("events/{id:guid}"), Authorize(Roles = Managers)]
    public Task<EventReport> ForEvent(Guid id, CancellationToken ct) => reports.ForEvent(Caller, id, ct);
    [HttpGet("registrations.csv"), Authorize(Roles = Managers), Produces("text/csv"), ProducesResponseType(typeof(string), 200)]
    public Task Registrations([FromQuery] Guid? eventId, CancellationToken ct) => Export(eventId, false, ct);
    [HttpGet("attendance.csv"), Authorize(Roles = Managers), Produces("text/csv"), ProducesResponseType(typeof(string), 200)]
    public Task Attendance([FromQuery] Guid? eventId, CancellationToken ct) => Export(eventId, true, ct);
    private async Task Export(Guid? id, bool attendance, CancellationToken ct)
    {
        if (id.HasValue) await queries.RequireOwner(Caller, id.Value, ct);
        Response.ContentType = "text/csv; charset=utf-8";
        Response.Headers.ContentDisposition = attendance ? "attachment; filename=attendance.csv" : "attachment; filename=registrations.csv";
        await using var writer = new StreamWriter(Response.Body, new UTF8Encoding(false), 8192, leaveOpen: true);
        await reports.Export(Caller, id, attendance, writer, ct);
    }
}
