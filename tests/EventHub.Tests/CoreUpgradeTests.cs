using System.Net.Http.Json;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventHub.Tests;

public sealed partial class CoreApiTests
{
    [Fact]
    public async Task Concurrent_capacity_growth_and_registration_fill_exactly_the_new_capacity()
    {
        var (owner, id, input) = await Event(1);
        var participants = await Task.WhenAll(Enumerable.Range(0, 7).Select(_ => Person()));
        input["capacity"] = 3;
        var requests = participants.Select(p => Book(id, p)).Append(Call("PUT", $"events/{id}", owner, input));
        await Task.WhenAll(requests);
        var report = await Call("GET", $"reports/events/{id}", owner);
        Assert.Equal(3, report.GetProperty("confirmed").GetInt32());
        Assert.Equal(4, report.GetProperty("waitlisted").GetInt32());
        Assert.Equal(0, report.GetProperty("availableSeats").GetInt32());
    }
    [Fact]
    public async Task Upgrade_preserves_preexisting_identity_event_booking_and_notification()
    {
        using var scope = factory.Services.CreateScope();
        var connection = scope.ServiceProvider.GetRequiredService<EventHubDbContext>().Database.GetConnectionString();
        var name = "EventHubTest_" + Guid.NewGuid().ToString("N");
        var sql = new SqlConnectionStringBuilder(connection) { InitialCatalog = name };
        await using var db = new EventHubDbContext(new DbContextOptionsBuilder<EventHubDbContext>().UseSqlServer(sql.ConnectionString).Options);
        try
        {
            await db.GetService<IMigrator>().MigrateAsync("20261201084224_InitialFoundation");
            var user = new AppUser { Id = Guid.NewGuid(), DisplayName = "Pre-upgrade fixture", Email = "fixture@local.test", NormalizedEmail = "FIXTURE@LOCAL.TEST" };
            var category = new Category { Id = Guid.NewGuid(), Name = "Original category" };
            db.AddRange(user, category);
            await db.SaveChangesAsync();
            var e = new Event
            {
                Id = Guid.NewGuid(),
                CategoryId = category.Id,
                OrganiserId = user.Id,
                Title = "Original event",
                Description = "Existing record",
                Type = EventType.Offline,
                Venue = "Existing venue",
                Status = EventStatus.Published,
                Capacity = 2,
                StartsAt = DateTimeOffset.UtcNow.AddDays(2),
                EndsAt = DateTimeOffset.UtcNow.AddDays(3),
                RegistrationClosesAt = DateTimeOffset.UtcNow.AddDays(1)
            };
            db.Add(e);
            await db.SaveChangesAsync();
            var booking = Guid.NewGuid(); var notification = Guid.NewGuid(); var now = DateTimeOffset.UtcNow;
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Bookings (Id,EventId,ParticipantId,Status,Attendance,CreatedAt) VALUES ({booking},{e.Id},{user.Id},0,0,{now})");
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Notifications (Id,EventId,RecipientId,Kind,Message,CreatedAt) VALUES ({notification},{e.Id},{user.Id},'Confirmed','Original notice',{now})");
            db.ChangeTracker.Clear();
            await db.Database.MigrateAsync();
            await db.Database.MigrateAsync();
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal("Pre-upgrade fixture", (await db.Users.SingleAsync()).DisplayName);
            Assert.Equal("Original event", (await db.Events.SingleAsync()).Title);
            Assert.Equal(category.Id, (await db.Categories.SingleAsync()).Id);
            var persisted = await db.Bookings.SingleAsync();
            Assert.Equal(booking, persisted.Id); Assert.Null(persisted.RequestId);
            Assert.Equal(BookingStatus.Confirmed, persisted.Status);
            var notice = await db.Notifications.SingleAsync();
            Assert.Equal(notification, notice.Id); Assert.Null(notice.ReminderBookingId);
            Assert.Equal(24, (await db.Settings.SingleAsync()).ReminderLeadHours);
        }
        finally
        {
            if (db.Database.GetDbConnection().Database == name) await db.Database.EnsureDeletedAsync();
        }
    }
    [Fact]
    public async Task Production_without_SMTP_cannot_use_the_development_mailbox()
    {
        using var site = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Recovery:DevelopmentMailbox"] = "true",
                ["Recovery:Smtp:Host"] = "",
                ["Recovery:Smtp:From"] = ""
            }));
        });
        using var client = site.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        foreach (var email in new[] { "participant@seed.test", "unknown@local.test" })
        {
            using var response = await client.PostAsJsonAsync("/api/auth/forgot-password", new { email });
            Assert.Equal(503, (int)response.StatusCode);
            Assert.DoesNotContain("token", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
