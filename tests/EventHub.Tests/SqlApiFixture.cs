using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using EventHub.Application.Authentication;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventHub.Tests;

public sealed class SqlApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string databaseName = "EventHubTest_" + Guid.NewGuid().ToString("N");
    public string Key { get; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    public string Password { get; } = "T!a7" + Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
    private bool databaseOpened;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var source = Environment.GetEnvironmentVariable("EVENTHUB_TEST_SQL");
        if (string.IsNullOrEmpty(source) && !OperatingSystem.IsWindows())
            throw new InvalidOperationException("Set EVENTHUB_TEST_SQL to a SQL Server connection with test database creation rights.");
        var sql = new SqlConnectionStringBuilder(source ??
            @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Encrypt=true;TrustServerCertificate=true")
            { InitialCatalog = databaseName };
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            var values = new Dictionary<string, string?>
            {
                ["ConnectionStrings:EventHub"] = sql.ConnectionString,
                ["Jwt:SigningKey"] = Key, ["Jwt:Issuer"] = "EventHub.Tests", ["Jwt:Audience"] = "EventHub.TestClient",
                ["DevelopmentSeed:Enabled"] = "true"
            };
            foreach (var slot in new[] { "Admin", "Organiser", "Participant" })
            {
                values[$"DevelopmentSeed:{slot}:Email"] = slot.ToLowerInvariant() + "@seed.test";
                values[$"DevelopmentSeed:{slot}:Password"] = Password;
            }
            config.AddInMemoryCollection(values);
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        if (db.Database.GetDbConnection().Database != databaseName)
            throw new InvalidOperationException("Refusing to initialize an unexpected test database.");
        await db.Database.MigrateAsync();
        databaseOpened = true;
        await InitializeRolesAsync(scope.ServiceProvider);
    }

    public static Task InitializeRolesAsync(IServiceProvider sp) => IdentityBootstrap.InitializeAsync(
        sp.GetRequiredService<EventHubDbContext>(), sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>(),
        sp.GetRequiredService<UserManager<AppUser>>(), sp.GetRequiredService<IConfiguration>(), true);

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (databaseOpened)
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
            if (db.Database.GetDbConnection().Database == databaseName) await db.Database.EnsureDeletedAsync();
        }
        await base.DisposeAsync();
    }

    public HttpClient Client(string? token = null)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<string> RegisterAsync()
    {
        var email = Guid.NewGuid().ToString("N") + "@user.test";
        using var client = Client();
        using var response = await client.PostAsJsonAsync("/api/auth/register", new { email, displayName = "Test Participant", password = Password });
        response.EnsureSuccessStatusCode();
        return email;
    }

    public async Task<LoginResponse> LoginAsync(string email)
    {
        using var client = Client();
        using var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }
}
