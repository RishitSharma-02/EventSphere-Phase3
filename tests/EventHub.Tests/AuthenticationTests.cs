using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using EventHub.Application.Authentication;
using EventHub.Domain.Constants;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace EventHub.Tests;

public sealed class AuthenticationTests(SqlApiFixture factory) : IClassFixture<SqlApiFixture>
{
    [Fact]
    public async Task Registration_assigns_participant_and_persists_an_Identity_hash()
    {
        var email = await factory.RegisterAsync();
        var session = await factory.LoginAsync(email);
        using var client = factory.Client(session.AccessToken);
        var me = await client.GetFromJsonAsync<AccountInfo>("/api/auth/me");
        Assert.Equal(email, me!.Email);
        Assert.Equal([Roles.Participant], me.Roles);
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = await users.FindByEmailAsync(email);
        Assert.NotNull(user!.PasswordHash);
        Assert.NotEqual(factory.Password, user.PasswordHash);
        Assert.True(await users.CheckPasswordAsync(user, factory.Password));
    }

    [Theory]
    [InlineData("invalid", "Valid-Password123", "Name")]
    [InlineData("valid@user.test", "weak", "Name")]
    [InlineData("valid@user.test", "Valid-Password123", " ")]
    [InlineData("valid@user.test", "alllowercasepassword", "Name")]
    public async Task Invalid_registration_returns_problem_details(string email, string password, string displayName)
    {
        using var client = factory.Client();
        using var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password, displayName });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task Public_registration_rejects_role_field_and_creates_no_user()
    {
        using var client = factory.Client();
        var email = Guid.NewGuid() + "@user.test";
        var result = await client.PostAsJsonAsync("/api/auth/register",
            new { email, password = factory.Password, displayName = "Test", role = Roles.SuperAdmin });
        Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
        using var scope = factory.Services.CreateScope();
        Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByEmailAsync(email));
    }

    [Fact]
    public async Task Concurrent_case_insensitive_registrations_create_one_complete_account()
    {
        var address = Guid.NewGuid().ToString("N") + "@user.test";
        using var client = factory.Client();
        var results = await Task.WhenAll(new[] { address, address.ToUpperInvariant() }.Select(email =>
            client.PostAsJsonAsync("/api/auth/register", new { email, password = factory.Password, displayName = "Test" })));
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(results, r => r.StatusCode == HttpStatusCode.Conflict);
        var session = await factory.LoginAsync(address);
        Assert.Equal([Roles.Participant], session.User.Roles);
    }

    [Theory]
    [InlineData("admin", "admin")]
    [InlineData("organiser", "organiser")]
    [InlineData("participant", "participant")]
    public async Task Each_role_can_only_open_its_authorized_area(string account, string allowed)
    {
        var session = await factory.LoginAsync(account + "@seed.test");
        using var client = factory.Client(session.AccessToken);
        foreach (var area in new[] { "admin", "organiser", "participant" })
        {
            using var response = await client.GetAsync("/api/access/" + area);
            Assert.Equal(area == allowed ? HttpStatusCode.NoContent : HttpStatusCode.Forbidden, response.StatusCode);
            if (area != allowed) Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        }
    }

    [Theory]
    [InlineData("/api/auth/me")]
    [InlineData("/api/access/participant")]
    [InlineData("/api/access/organiser")]
    [InlineData("/api/access/admin")]
    public async Task Anonymous_request_requires_authentication(string path)
    {
        using var client = factory.Client();
        using var result = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
        Assert.Equal("application/problem+json", result.Content.Headers.ContentType!.MediaType);
    }

    [Theory]
    [InlineData("expired")]
    [InlineData("signature")]
    [InlineData("audience")]
    [InlineData("issuer")]
    public async Task Invalid_token_is_rejected(string scenario)
    {
        var session = await factory.LoginAsync("participant@seed.test");
        var handler = new JwtSecurityTokenHandler();
        var original = handler.ReadJwtToken(session.AccessToken);
        var key = scenario == "signature" ? RandomNumberGenerator.GetBytes(48) : Convert.FromBase64String(factory.Key);
        var jwt = new JwtSecurityToken(scenario == "issuer" ? "wrong" : original.Issuer,
            scenario == "audience" ? "wrong" : original.Audiences.Single(),
            original.Claims.Where(c => c.Type is not ("iss" or "aud" or "nbf" or "exp")),
            DateTime.UtcNow.AddHours(-2), scenario == "expired" ? DateTime.UtcNow.AddHours(-1) : DateTime.UtcNow.AddMinutes(1),
            new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256));
        using var client = factory.Client(handler.WriteToken(jwt));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Sign_out_revokes_all_previously_issued_tokens()
    {
        var email = await factory.RegisterAsync();
        using var first = factory.Client((await factory.LoginAsync(email)).AccessToken);
        using var second = factory.Client((await factory.LoginAsync(email)).AccessToken);
        Assert.Equal(HttpStatusCode.NoContent, (await first.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("/api/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Stored_account_and_role_changes_invalidate_existing_access(bool deactivate)
    {
        var email = await factory.RegisterAsync();
        var session = await factory.LoginAsync(email);
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = (await users.FindByEmailAsync(email))!;
        if (deactivate) { user.IsActive = false; Assert.True((await users.UpdateAsync(user)).Succeeded); }
        else Assert.True((await users.RemoveFromRoleAsync(user, Roles.Participant)).Succeeded);
        using var client = factory.Client(session.AccessToken);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
        if (deactivate) Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync("/api/auth/login", new { email, password = factory.Password })).StatusCode);
    }

    [Fact]
    public async Task Repeated_wrong_passwords_lock_the_account()
    {
        var email = await factory.RegisterAsync();
        using var client = factory.Client();
        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/login",
                new { email, password = "incorrect" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/auth/login",
            new { email, password = factory.Password })).StatusCode);
    }

    [Fact]
    public async Task Initialization_is_repeatable_and_production_seed_is_rejected()
    {
        using var scope = factory.Services.CreateScope();
        var sp = scope.ServiceProvider;
        await SqlApiFixture.InitializeRolesAsync(sp);
        var db = sp.GetRequiredService<EventHubDbContext>();
        Assert.Equal(3, await db.Roles.CountAsync());
        Assert.Equal(3, await db.Users.CountAsync(x => x.Email!.EndsWith("@seed.test")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => IdentityBootstrap.InitializeAsync(db,
            sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>(), sp.GetRequiredService<UserManager<AppUser>>(),
            sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>(), false));
    }

    [Fact]
    public async Task Health_and_development_openapi_match_the_live_api()
    {
        using var client = factory.Client();
        foreach (var path in new[] { "/health", "/health/ready", "/swagger/index.html" })
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(path)).StatusCode);
        var swagger = await client.GetStringAsync("/swagger/v1/swagger.json");
        Assert.Contains("/api/auth/login", swagger);
        Assert.Contains("Bearer", swagger);
    }
}
