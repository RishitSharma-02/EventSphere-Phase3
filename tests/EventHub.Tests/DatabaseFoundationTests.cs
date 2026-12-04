using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventHub.Tests;

public sealed class DatabaseFoundationTests(SqlApiFixture factory) : IClassFixture<SqlApiFixture>
{
    [Fact]
    public async Task Migration_enforces_capacity_and_one_active_booking_while_preserving_history()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        Assert.False(db.Database.HasPendingModelChanges());
        var organiser = await db.Users.SingleAsync(x => x.Email == "organiser@seed.test");
        var participant = await db.Users.SingleAsync(x => x.Email == "participant@seed.test");
        var category = new Category { Id = Guid.NewGuid(), Name = "Fixture category" };
        db.Add(category);
        await db.SaveChangesAsync();
        var sample = new Event { Id = Guid.NewGuid(), Title = "Schema test", Description = "Fixture", Capacity = 0,
            CategoryId = category.Id, OrganiserId = organiser.Id, StartsAt = DateTimeOffset.UtcNow.AddDays(3),
            EndsAt = DateTimeOffset.UtcNow.AddDays(4), RegistrationClosesAt = DateTimeOffset.UtcNow.AddDays(2) };
        db.Add(sample);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        sample.Capacity = 10;
        await db.SaveChangesAsync();
        Assert.NotEmpty(sample.Version!);
        var first = new Booking { EventId = sample.Id, ParticipantId = participant.Id };
        db.Add(first);
        await db.SaveChangesAsync();
        var second = new Booking { EventId = sample.Id, ParticipantId = participant.Id, Status = BookingStatus.Waitlisted };
        db.Add(second);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        db.Entry(second).State = EntityState.Detached;
        first.Status = BookingStatus.Cancelled;
        first.CancelledAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        db.Add(second);
        await db.SaveChangesAsync();
        Assert.Equal(2, await db.Bookings.CountAsync(b => b.EventId == sample.Id));
    }

    [Fact]
    public async Task Seed_email_collision_cannot_elevate_a_registered_participant()
    {
        var email = await factory.RegisterAsync();
        using var scope = factory.Services.CreateScope();
        var sp = scope.ServiceProvider;
        var config = new ConfigurationBuilder().AddConfiguration(sp.GetRequiredService<IConfiguration>())
            .AddInMemoryCollection(new Dictionary<string, string?> { ["DevelopmentSeed:Admin:Email"] = email }).Build();
        await Assert.ThrowsAsync<InvalidOperationException>(() => IdentityBootstrap.InitializeAsync(
            sp.GetRequiredService<EventHubDbContext>(), sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>(),
            sp.GetRequiredService<UserManager<AppUser>>(), config, true));
        Assert.Equal(["Participant"], (await factory.LoginAsync(email)).User.Roles);
    }
}
