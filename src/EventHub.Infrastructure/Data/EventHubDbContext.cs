using EventHub.Domain.Entities;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Data;

public sealed class EventHubDbContext(DbContextOptions<EventHubDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<PlatformSettings> Settings => Set<PlatformSettings>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        var settings = model.Entity<PlatformSettings>();
        settings.Property(x => x.Id).ValueGeneratedNever();
        settings.ToTable("Settings", t => t.HasCheckConstraint("CK_Settings_Singleton", "[Id] = 1 AND [ReminderLeadHours] BETWEEN 1 AND 168"));
        settings.HasData(new PlatformSettings { Id = 1, ReminderLeadHours = 24 });
        var users = model.Entity<AppUser>();
        users.Property(x => x.DisplayName).HasMaxLength(100);
        users.Property(x => x.Email).IsRequired();
        users.Property(x => x.NormalizedEmail).IsRequired();
        users.HasIndex(x => x.NormalizedEmail).IsUnique();
        var categories = model.Entity<Category>();
        categories.Property(x => x.Name).HasMaxLength(100);
        categories.HasIndex(x => x.Name).IsUnique();
        var events = model.Entity<Event>();
        events.Property(x => x.Title).HasMaxLength(180);
        events.Property(x => x.Description).HasMaxLength(4000);
        events.Property(x => x.Venue).HasMaxLength(300);
        events.Property(x => x.MeetingLink).HasMaxLength(2048);
        events.Property(x => x.Version).IsRowVersion();
        events.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        events.HasOne<AppUser>().WithMany().HasForeignKey(x => x.OrganiserId).OnDelete(DeleteBehavior.Restrict);
        events.HasIndex(x => new { x.Status, x.StartsAt });
        events.ToTable("Events", t =>
        {
            t.HasCheckConstraint("CK_Events_Capacity", "[Capacity] > 0");
            t.HasCheckConstraint("CK_Events_Dates", "[EndsAt] > [StartsAt] AND [RegistrationClosesAt] <= [StartsAt]");
            t.HasCheckConstraint("CK_Events_Status", "[Status] IN (0,1,2,3)");
            t.HasCheckConstraint("CK_Events_Type", "[Type] IN (0,1)");
        });

        var bookings = model.Entity<Booking>();
        bookings.HasOne<Event>().WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        bookings.HasOne<AppUser>().WithMany().HasForeignKey(x => x.ParticipantId).OnDelete(DeleteBehavior.Restrict);
        bookings.HasIndex(x => new { x.EventId, x.ParticipantId, x.RequestId }).IsUnique().HasFilter("[RequestId] IS NOT NULL");
        bookings.Property(x => x.Version).IsRowVersion();
        // A cancelled entry remains in history and allows a later registration.
        bookings.HasIndex(x => new { x.EventId, x.ParticipantId }).IsUnique().HasFilter("[Status] <> 2");
        bookings.HasIndex(x => new { x.EventId, x.Status, x.CreatedAt, x.Id });
        bookings.ToTable("Bookings", t =>
        {
            t.HasCheckConstraint("CK_Bookings_Status", "[Status] IN (0,1,2)");
            t.HasCheckConstraint("CK_Bookings_Attendance", "[Attendance] IN (0,1,2)");
            t.HasCheckConstraint("CK_Bookings_CancelledAt", "([Status] = 2 AND [CancelledAt] IS NOT NULL) OR ([Status] <> 2 AND [CancelledAt] IS NULL)");
        });

        var notifications = model.Entity<Notification>();
        notifications.HasOne<Booking>().WithMany().HasForeignKey(x => x.ReminderBookingId).OnDelete(DeleteBehavior.Restrict);
        notifications.HasIndex(x => x.ReminderBookingId).IsUnique().HasFilter("[ReminderBookingId] IS NOT NULL");
        notifications.Property(x => x.Kind).HasMaxLength(50);
        notifications.Property(x => x.Message).HasMaxLength(1000);
        notifications.HasOne<AppUser>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
        notifications.HasOne<Event>().WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        notifications.HasIndex(x => new { x.RecipientId, x.ReadAt, x.CreatedAt });
    }
}
