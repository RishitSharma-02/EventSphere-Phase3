using System.Net.Http.Json;
using System.Text.Json;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Operations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventHub.Tests;

public sealed partial class CoreApiTests
{
    [Fact]
    public async Task Admin_user_search_role_changes_self_protection_and_revocation()
    {
        var admin = await Admin(); var p = await Person();
        var profile = await Call("PUT", "auth/profile", p, new { displayName = "Updated Name" });
        Assert.Equal("Updated Name", profile.GetProperty("displayName").GetString());
        Assert.Equal(p.User.Id, Id((await Call("GET", "admin/users?search=" + p.User.Email, admin)).GetProperty("items")[0]));
        await Call("GET", "admin/users", p, expected: 403);
        await Call("PUT", $"admin/users/{p.User.Id}/role", p, new { role = "Super Admin" }, 403);
        await Call("PUT", $"admin/users/{admin.User.Id}/active", admin, new { isActive = false }, 409);
        await Call("PUT", $"admin/users/{admin.User.Id}/role", admin, new { role = "Participant" }, 409);
        await Call("PUT", $"admin/users/{p.User.Id}/role", admin, new { role = "other" }, 400);
        var updated = await Call("PUT", $"admin/users/{p.User.Id}/role", admin, new { role = "Event Organiser" });
        Assert.Equal(new[] { "Event Organiser" }, updated.GetProperty("roles").EnumerateArray().Select(x => x.GetString()));
        await Call("GET", "auth/me", p, expected: 401);
        var organiser = await factory.LoginAsync(p.User.Email);
        await Call("GET", "events/managed", organiser);
        await Call("PUT", $"admin/users/{p.User.Id}/active", admin, new { isActive = false });
        await Call("GET", "events/managed", organiser, expected: 401);
        await Call("POST", "auth/login", body: new { p.User.Email, password = factory.Password }, expected: 401);
        await Call("PUT", $"admin/users/{p.User.Id}/active", admin, new { isActive = true });
        await Call("GET", "events/managed", organiser, expected: 401);
        await Call("GET", "events/managed", await factory.LoginAsync(p.User.Email));
    }
    [Fact]
    public async Task Reset_is_private_expiring_single_use_and_revokes_existing_JWT()
    {
        var p = await Person();
        var email = p.User.Email; var newPassword = "New!Aa93" + Guid.NewGuid();
        await Call("POST", "auth/forgot-password", body: new { email = "missing@absent.test" }, expected: 202);
        await Call("POST", "auth/forgot-password", body: new { email }, expected: 202);
        var token = ReadToken(email);
        await Call("POST", "auth/reset-password", body: new { email, token = "invalid", newPassword }, expected: 400);
        using (var expired = factory.WithWebHostBuilder(b => b.ConfigureServices(s => s.PostConfigure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.Zero))))
        using (var client = expired.CreateClient())
        using (var response = await client.PostAsJsonAsync("/api/auth/reset-password", new { email, token, newPassword }))
            Assert.Equal(400, (int)response.StatusCode);
        await Call("POST", "auth/reset-password", body: new { email, token, newPassword }, expected: 204);
        await Call("POST", "auth/reset-password", body: new { email, token, newPassword }, expected: 400);
        await Call("GET", "auth/me", p, expected: 401);
        await Call("POST", "auth/login", body: new { email, password = factory.Password }, expected: 401);
        await Call("POST", "auth/login", body: new { email, password = newPassword });
    }
    private static string ReadToken(string email)
    {
        foreach (var path in Directory.GetFiles(ResetDelivery.Mailbox, "*.json"))
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            if (json.RootElement.GetProperty("email").GetString() != email) continue;
            var result = json.RootElement.GetProperty("token").GetString()!;
            File.Delete(path);
            return result;
        }
        throw new InvalidOperationException("Expected a private development reset message.");
    }
    [Fact]
    public async Task Reminder_uniqueness_inbox_privacy_and_read_state()
    {
        var admin = await Admin(); var p = await Person(); var stranger = await Person();
        var (_, e, _) = await Event(1); await Book(e, p); await Book(e, stranger);
        await Call("GET", "admin/settings", admin);
        await Call("PUT", "admin/settings", admin, new { reminderLeadHours = 0 }, 400);
        await Call("PUT", "admin/settings", admin, new { reminderLeadHours = 24 });
        await Call("POST", "admin/reminders/run", stranger, expected: 403);
        await Task.WhenAll(Call("POST", "admin/reminders/run", admin), Call("POST", "admin/reminders/run", admin));
        await Call("POST", "admin/reminders/run", admin);
        var notices = (await Call("GET", "notifications?unread=true", p)).GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(2, notices.Length);
        var reminder = Assert.Single(notices, n => n.GetProperty("kind").GetString() == "EventReminder");
        Assert.Equal(1, (await Call("GET", "notifications", stranger)).GetProperty("total").GetInt32());
        await Call("POST", $"notifications/{Id(reminder)}/read", stranger, expected: 404);
        await Call("POST", $"notifications/{Id(reminder)}/read", p, expected: 204);
        Assert.Equal(1, (await Call("GET", "notifications/unread-count", p)).GetProperty("count").GetInt32());
        await Call("POST", "notifications/read-all", p, expected: 204);
        Assert.Equal(0, (await Call("GET", "notifications/unread-count", p)).GetProperty("count").GetInt32());
    }
    [Fact]
    public async Task Attendance_completion_and_CSV_enforce_scope_and_confirmed_status()
    {
        var (owner, e, input) = await Event(1);
        var p = await Person(); var waiting = await Person();
        input["title"] = "=Conf, \"CSV\"";
        await Call("PUT", $"events/{e}", owner, input);
        var seat = await Call("POST", $"events/{e}/participants/{p.User.Id}/booking", owner);
        var wait = await Book(e, waiting);
        var path = $"events/{e}/bookings/{Id(seat)}/attendance";
        await Call("PUT", path, owner, new { attendance = "Present" }, 409);
        await SetTimes(e, -1, 1, -2);
        await Call("PUT", path, p, new { attendance = "Present" }, 403);
        await Call("PUT", $"events/{e}/bookings/{Id(wait)}/attendance", owner, new { attendance = "Present" }, 409);
        await Call("PUT", path, owner, new { attendance = "Absent" });
        await Call("PUT", path, owner, new { attendance = "Present" });
        Assert.Equal(1, (await Call("GET", $"events/{e}/attendance", owner)).GetProperty("present").GetInt32());
        Assert.Equal(1, (await Call("GET", $"events/{e}/participants?status=Confirmed", owner)).GetProperty("total").GetInt32());
        Assert.Equal(2, (await Call("GET", $"bookings?eventId={e}", await Admin())).GetProperty("total").GetInt32());
        UsingCsv(await Csv(owner.AccessToken, $"attendance.csv?eventId={e}"), p.User.Email, waiting.User.Email);
        var registrations = await Csv(owner.AccessToken, $"registrations.csv?eventId={e}");
        Assert.Contains(waiting.User.Email, registrations);
        Assert.Contains("\"'=Conf, \"\"CSV\"\"\"", registrations);
        await Call("GET", "reports/registrations.csv", p, expected: 403);
        await SetTimes(e, -3, -1, -4);
        Assert.Equal("Completed", Status(await Call("POST", $"events/{e}/complete", owner)));
        await Call("POST", $"events/{e}/cancel", owner, expected: 409);
    }
    private static void UsingCsv(string csv, string confirmed, string waiting)
    {
        Assert.Contains(confirmed, csv);
        Assert.DoesNotContain(waiting, csv);
        Assert.Contains("Confirmed,Present", csv);
    }
    private async Task<string> Csv(string token, string route)
    {
        using var client = factory.Client(token);
        using var response = await client.GetAsync("/api/reports/" + route);
        response.EnsureSuccessStatusCode();
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadAsStringAsync();
    }
    [Fact]
    public async Task All_three_dashboards_reflect_real_changes_and_respect_role_scope()
    {
        var admin = await Admin(); var owner = await Owner(); var p = await Person(); var w = await Person();
        var before = await Call("GET", "reports/admin", admin); var old = await Call("GET", "reports/organiser", owner);
        var (_, e, input) = await Event(1);
        var b = await Book(e, p); await Book(e, w);
        var view = await Call("GET", "reports/admin", admin);
        Assert.Equal(before.GetProperty("totalEvents").GetInt32() + 1, view.GetProperty("totalEvents").GetInt32());
        Assert.Equal(before.GetProperty("totalRegistrations").GetInt32() + 2, view.GetProperty("totalRegistrations").GetInt32());
        Assert.True(view.GetProperty("bookingTrends").GetArrayLength() > 0);
        Assert.True(view.GetProperty("categoryDistribution").GetArrayLength() > 0);
        var eventReport = await Call("GET", $"reports/events/{e}", owner);
        Assert.Equal(1, eventReport.GetProperty("confirmed").GetInt32()); Assert.Equal(1, eventReport.GetProperty("waitlisted").GetInt32());
        var organiser = await Call("GET", "reports/organiser", owner);
        Assert.Equal(old.GetProperty("totalOwnedEvents").GetInt32() + 1, organiser.GetProperty("totalOwnedEvents").GetInt32());
        Assert.Equal(old.GetProperty("availableSeats").GetInt64(), organiser.GetProperty("availableSeats").GetInt64());
        var mine = await Call("GET", "reports/participant", w);
        Assert.Equal(1, mine.GetProperty("waitlistedBookings").GetInt32());
        Assert.Equal(0, mine.GetProperty("confirmedBookings").GetInt32());
        Assert.Equal(e, mine.GetProperty("upcomingBookedEvents")[0].GetProperty("eventId").GetGuid());
        await Cancel(e, b, p);
        Assert.Equal(1, (await Call("GET", "reports/participant", p)).GetProperty("cancelledBookings").GetInt32());
        Assert.Equal(1, (await Call("GET", "reports/participant", w)).GetProperty("confirmedBookings").GetInt32());
        await Call("GET", "reports/admin", owner, expected: 403);
        await Call("GET", "reports/organiser", p, expected: 403);
    }
    [Fact]
    public async Task Ineligible_waiter_is_closed_before_next_eligible_waiter_is_promoted()
    {
        var (_, e, _) = await Event(1); var a = await Person(); var w = await Person(); var next = await Person();
        var first = await Book(e, a); var wait = await Book(e, w); var last = await Book(e, next);
        var admin = await Admin();
        await Call("PUT", $"admin/users/{w.User.Id}/active", admin, new { isActive = false });
        await Cancel(e, first, a);
        Assert.Equal("Cancelled", Status(await Call("GET", $"bookings/{Id(wait)}", admin)));
        Assert.Equal("Confirmed", Status(await Call("GET", $"bookings/{Id(last)}", next)));
    }
}
