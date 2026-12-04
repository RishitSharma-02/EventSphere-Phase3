using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Text.Json.Serialization;
using EventHub.API.Configuration;
using EventHub.API.Middleware;
using EventHub.Domain.Constants;
using EventHub.Infrastructure;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var initialize = args.Contains("--initialize", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--initialize").ToArray());
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().Build());
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues:false));
});
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("recovery", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 12, Window = TimeSpan.FromMinutes(10), QueueLimit = 0 }));
});
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = c =>
    c.ProblemDetails.Extensions["traceId"] = c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
{
    var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
    if (origins.Length > 0) p.WithOrigins(origins).WithMethods("GET", "POST", "PUT", "DELETE").WithHeaders("Authorization", "Content-Type", "Idempotency-Key");
}));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo { Title = "EventHub API", Version = "v1" });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    o.OperationFilter<ProtectedOperationFilter>();
});

var app = builder.Build();
if (initialize)
{
    using var scope = app.Services.CreateScope();
    var sp = scope.ServiceProvider;
    await IdentityBootstrap.InitializeAsync(sp.GetRequiredService<EventHubDbContext>(),
        sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>(), sp.GetRequiredService<UserManager<AppUser>>(),
        app.Configuration, app.Environment.IsDevelopment());
    return;
}
app.UseExceptionHandler();
app.UseStatusCodePages();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
    app.Use(async (context, next) =>
    {
        if (context.Request.IsHttps) await next();
        else context.Response.StatusCode = StatusCodes.Status400BadRequest;
    });
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.MapGet("/health/ready", async (EventHubDbContext db, CancellationToken token) =>
{
    try
    {
        var names = Roles.All.ToArray();
        if (await db.Roles.CountAsync(r => names.Contains(r.Name!), token) == names.Length &&
            await db.Settings.AnyAsync(s => s.Id == 1, token))
            return Results.Ok(new { status = "ready" });
    }
    catch (Exception) when (!token.IsCancellationRequested) { /* Keep provider details out of the public response. */ }
    return Results.Problem(statusCode: 503, title: "Database schema or roles unavailable.");
}).AllowAnonymous();
app.Run();

public partial class Program { }
