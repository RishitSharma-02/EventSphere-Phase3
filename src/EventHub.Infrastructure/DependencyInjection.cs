using EventHub.Application.Operations;
using EventHub.Infrastructure.Operations;
using EventHub.Application.Authentication;
using EventHub.Infrastructure.Authentication;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EventHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<EventHubDbContext>(o => o.UseSqlServer(config.GetConnectionString("EventHub")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:EventHub before starting.")));
        services.AddIdentityCore<AppUser>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 12;
            o.Lockout.MaxFailedAccessAttempts = 5;
            o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<EventHubDbContext>().AddSignInManager().AddDefaultTokenProviders();
        services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromMinutes(20));
        services.AddOptions<JwtSettings>().Bind(config.GetSection("Jwt"))
            .Validate(o => o.IsValid(), "Configure Jwt issuer, audience, lifetime (1–60 minutes) and a Base64 signing key of at least 32 bytes.")
            .ValidateOnStart();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<TokenIssuer>();
        services.AddScoped<IEventLedger, EventLedger>();
        services.AddScoped<BookingWorkflow>();
        services.AddScoped<EventWorkflow>();
        services.AddScoped<Catalogue>();
        services.AddScoped<BookingQueries>();
        services.AddScoped<Inbox>();
        services.AddScoped<Reminders>();
        services.AddScoped<Reports>();
        services.AddScoped<AccountAdministration>();
        services.AddScoped<PasswordRecovery>();
        services.AddScoped<ResetDelivery>();
        services.AddHostedService<ReminderWorker>();
        services.AddSingleton(TimeProvider.System);
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, settings) =>
            {
                var jwt = settings.Value;
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, ValidIssuer = jwt.Issuer,
                    ValidateAudience = true, ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true, IssuerSigningKey = jwt.Key(),
                    ValidateLifetime = true, RequireExpirationTime = true, RequireSignedTokens = true,
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.Zero,
                    NameClaimType = "sub", RoleClaimType = "role"
                };
                options.Events.OnTokenValidated = ValidateAccountAsync;
            });
        return services;
    }

    private static async Task ValidateAccountAsync(TokenValidatedContext context)
    {
        var principal = context.Principal!;
        var users = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
        if (!Guid.TryParse(principal.FindFirst("sub")?.Value, out var id))
        {
            context.Fail("Invalid subject.");
            return;
        }
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null || !user.IsActive || user.SecurityStamp is null ||
            principal.FindFirst("session_version")?.Value != TokenIssuer.SessionVersion(user.SecurityStamp))
        {
            context.Fail("Session is no longer valid.");
            return;
        }
        var tokenRoles = principal.FindAll("role").Select(c => c.Value).ToHashSet(StringComparer.Ordinal);
        if (!tokenRoles.SetEquals(await users.GetRolesAsync(user))) context.Fail("Permissions have changed.");
    }
}
