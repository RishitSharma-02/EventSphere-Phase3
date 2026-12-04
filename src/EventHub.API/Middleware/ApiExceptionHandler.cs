using EventHub.Application.Operations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using EventHub.Application.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Middleware;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken token)
    {
        var (status, title) = exception switch
        {
            AccountException { Reason: AccountFailure.InvalidCredentials } => (401, "Sign-in was unsuccessful."),
            AccountException { Reason: AccountFailure.DuplicateEmail } => (409, "Email already registered."),
            AccountException { Reason: AccountFailure.InvalidInput } => (400, "Account validation failed."),
            RuleException rule => (rule.Status, rule.Message),
            DbUpdateConcurrencyException => (409,"The resource changed. Reload it and retry."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } } => (409,"The change conflicts with existing records."),
            _ => (500, "An unexpected error occurred.")
        };
        if (status == 500) logger.LogError(exception, "Unhandled error for request {TraceId}", context.TraceIdentifier);
        var details = new ProblemDetails { Status = status, Title = title,
            Detail = exception is AccountException ? exception.Message : null };
        details.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(details, options: null, contentType: "application/problem+json", cancellationToken: token);
        return true;
    }
}
