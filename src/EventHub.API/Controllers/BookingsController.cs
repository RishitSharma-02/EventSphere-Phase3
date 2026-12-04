using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[Route("api")]
public sealed class BookingsController(BookingWorkflow bookings, BookingQueries queries) : OperationsController
{
    [HttpPost("events/{eventId:guid}/bookings"), Authorize(Roles = Roles.Participant)]
    public Task<BookingReceipt> Register(Guid eventId, [FromHeader(Name = "Idempotency-Key")] Guid? key, CancellationToken ct) =>
        bookings.Register(Caller, eventId, Caller.Id, key, ct);
    [HttpPost("events/{eventId:guid}/participants/{participantId:guid}/booking"), Authorize(Roles = Managers)]
    public Task<BookingReceipt> Assign(Guid eventId, Guid participantId, [FromHeader(Name = "Idempotency-Key")] Guid? key, CancellationToken ct) =>
        bookings.Register(Caller, eventId, participantId, key, ct);
    [HttpPost("events/{eventId:guid}/bookings/{id:guid}/cancel")]
    public Task<BookingReceipt> Cancel(Guid eventId, Guid id, CancellationToken ct) => bookings.Cancel(Caller, eventId, id, ct);
    [HttpGet("bookings/mine"), Authorize(Roles = Roles.Participant)]
    public Task<Page<BookingRow>> Mine([FromQuery] BookingQuery q, CancellationToken ct) => queries.List(Caller, q, null, true, ct);
    [HttpGet("bookings/{id:guid}")]
    public Task<BookingRow> Detail(Guid id, CancellationToken ct) => queries.Get(Caller, id, ct);
    [HttpGet("bookings"), Authorize(Roles = Roles.SuperAdmin)]
    public Task<Page<BookingRow>> All([FromQuery] BookingQuery q, CancellationToken ct) => queries.List(Caller, q, null, false, ct);
    [HttpGet("events/{eventId:guid}/participants"), Authorize(Roles = Managers)]
    public Task<Page<BookingRow>> Participants(Guid eventId, [FromQuery] BookingQuery q, CancellationToken ct) => queries.List(Caller, q, eventId, false, ct);
    [HttpPut("events/{eventId:guid}/bookings/{id:guid}/attendance"), Authorize(Roles = Managers)]
    public Task<BookingReceipt> Mark(Guid eventId, Guid id, AttendanceInput input, CancellationToken ct) => bookings.Mark(Caller, eventId, id, input.Attendance!.Value, ct);
    [HttpGet("events/{eventId:guid}/attendance"), Authorize(Roles = Managers)]
    public Task<AttendanceSummary> Attendance(Guid eventId, CancellationToken ct) => queries.Attendance(Caller, eventId, ct);
}
