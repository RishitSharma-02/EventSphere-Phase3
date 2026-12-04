using System.Net.Http.Json;
using System.Text.Json;
using EventHub.Application.Authentication;
using EventHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Xunit.Abstractions;

namespace EventHub.Tests;

public sealed partial class CoreApiTests(SqlApiFixture factory, ITestOutputHelper output) : IClassFixture<SqlApiFixture>
{
    private Task<LoginResponse> Admin() => factory.LoginAsync("admin@seed.test");
    private Task<LoginResponse> Owner() => factory.LoginAsync("organiser@seed.test");
    private async Task<LoginResponse> Person() => await factory.LoginAsync(await factory.RegisterAsync());
    private static Guid Id(JsonElement element) => element.GetProperty("id").GetGuid();
    private static string? Status(JsonElement element) => element.GetProperty("status").GetString();
    private async Task<JsonElement> Call(string method, string path, LoginResponse? login = null, object? body = null, int expected = 200, Guid? key = null)
    {
        using var client = factory.Client(login?.AccessToken);
        using var request = new HttpRequestMessage(new HttpMethod(method), "/api/" + path);
        if (body != null) request.Content = JsonContent.Create(body);
        if (key.HasValue) request.Headers.Add("Idempotency-Key", key.ToString());
        using var response = await client.SendAsync(request);
        var content = await response.Content.ReadAsStringAsync();
        Assert.True((int)response.StatusCode == expected, $"{method} {path}: expected {expected}, got {(int)response.StatusCode}. {content}");
        if (content.Length == 0) return default;
        using var json = JsonDocument.Parse(content);
        return json.RootElement.Clone();
    }
    private Task<JsonElement> Category(LoginResponse admin) => Call("POST", "categories", admin, new { name = "Category " + Guid.NewGuid() }, 201);
    private static Dictionary<string, object> Input(Guid category, int capacity = 2)
    {
        var now = DateTimeOffset.UtcNow;
        return new()
        {
            ["title"] = "Event " + Guid.NewGuid(),
            ["description"] = "Workshop",
            ["categoryId"] = category,
            ["type"] = "Online",
            ["meetingLink"] = "https://meet.example.org/private",
            ["startsAt"] = now.AddHours(5),
            ["endsAt"] = now.AddHours(7),
            ["registrationClosesAt"] = now.AddHours(4),
            ["capacity"] = capacity
        };
    }
    private async Task<(LoginResponse Owner, Guid Id, Dictionary<string, object> Input)> Event(int capacity = 2, bool publish = true)
    {
        var owner = await Owner();
        var input = Input(Id(await Category(await Admin())), capacity);
        var id = Id(await Call("POST", "events", owner, input, 201));
        if (publish) await Call("POST", $"events/{id}/publish", owner);
        return (owner, id, input);
    }
    private Task<JsonElement> Book(Guid e, LoginResponse p, Guid? key = null, int expected = 200) =>
        Call("POST", $"events/{e}/bookings", p, expected: expected, key: key);
    private Task<JsonElement> Cancel(Guid e, JsonElement b, LoginResponse p, int expected = 200) =>
        Call("POST", $"events/{e}/bookings/{Id(b)}/cancel", p, expected: expected);
    private async Task SetTimes(Guid id, int startHours, int endHours, int closeHours)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        var now = DateTimeOffset.UtcNow;
        await db.Events.Where(e => e.Id == id).ExecuteUpdateAsync(s => s.SetProperty(e => e.StartsAt, now.AddHours(startHours))
            .SetProperty(e => e.EndsAt, now.AddHours(endHours)).SetProperty(e => e.RegistrationClosesAt, now.AddHours(closeHours)));
    }
    [Theory]
    [InlineData("capacity", 0)]
    [InlineData("dates", 1)]
    [InlineData("deadline", 2)]
    [InlineData("past", 3)]
    [InlineData("venue", 4)]
    [InlineData("link", 5)]
    public async Task Create_rejects_invalid_event(string name, int variant)
    {
        var input = Input(Id(await Category(await Admin())));
        switch (variant)
        {
            case 0: input["capacity"] = 0; break;
            case 1: input["endsAt"] = input["startsAt"]; break;
            case 2: input["registrationClosesAt"] = DateTimeOffset.UtcNow.AddDays(5); break;
            case 3: input["startsAt"] = DateTimeOffset.UtcNow.AddDays(-1); break;
            case 4: input["type"] = "Offline"; break;
            case 5: input["meetingLink"] = "http://meet.example.org/room"; break;
        }
        var problem = await Call("POST", "events", await Owner(), input, 400);
        Assert.Equal(400, problem.GetProperty("status").GetInt32());
        output.WriteLine($"Rejected invalid {name}.");
    }
    [Fact]
    public async Task Category_roles_uniqueness_references_search_and_deletion()
    {
        var admin = await Admin(); var owner = await Owner();
        await Call("GET", "categories", expected: 401);
        await Call("POST", "categories", owner, new { name = "No" }, 403);
        var category = await Category(admin);
        var id = Id(category); var name = "Revised " + Guid.NewGuid();
        await Call("PUT", $"categories/{id}", admin, new { name });
        await Call("POST", "categories", admin, new { name = name.ToUpperInvariant() }, 409);
        Assert.Equal(1, (await Call("GET", "categories?search=" + Uri.EscapeDataString(name), owner)).GetProperty("total").GetInt32());
        var draft = await Call("POST", "events", owner, Input(id), 201);
        await Call("DELETE", $"categories/{id}", admin, expected: 409);
        await Call("DELETE", $"events/{Id(draft)}", owner, expected: 204);
        await Call("DELETE", $"categories/{id}", admin, expected: 204);
        await Call("GET", "events?pageSize=101", owner, expected: 400);
    }
    [Fact]
    public async Task Ownership_lifecycle_visibility_link_and_booking_history()
    {
        var (owner, e, input) = await Event(publish: false);
        var person = await Person(); var admin = await Admin();
        var email = Guid.NewGuid() + "@org.test";
        await Call("POST", "admin/organisers", admin, new { email, password = factory.Password, displayName = "Other organiser" }, 201);
        var other = await factory.LoginAsync(email);
        await Call("GET", $"events/{e}", person, expected: 404);
        await Call("PUT", $"events/{e}", other, input, 403);
        await Call("POST", $"events/{e}/publish", other, expected: 403);
        await Call("GET", $"events/{e}/participants", other, expected: 403);
        await Call("POST", $"events/{e}/complete", owner, expected: 409);
        await Book(e, person, expected: 409);
        await Call("POST", $"events/{e}/publish", owner);
        await Call("POST", $"events/{e}/publish", owner, expected: 409);
        await Call("DELETE", $"events/{e}", owner, expected: 409);
        var list = await Call("GET", "events?sort=title&categoryId=" + input["categoryId"], person);
        Assert.Equal(1, list.GetProperty("total").GetInt32());
        Assert.Equal(JsonValueKind.Null, list.GetProperty("items")[0].GetProperty("meetingLink").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await Call("GET", $"events/{e}", person)).GetProperty("meetingLink").ValueKind);
        var b = await Book(e, person);
        Assert.Equal("Confirmed", Status(b));
        Assert.Equal(input["meetingLink"], (await Call("GET", $"events/{e}", person)).GetProperty("meetingLink").GetString());
        await Call("GET", $"bookings/{Id(b)}", other, expected: 404);
        await Call("GET", $"reports/events/{e}", other, expected: 403);
        await Call("GET", $"reports/attendance.csv?eventId={e}", other, expected: 403);
        await Call("GET", "events/managed", person, expected: 403);
        Assert.Equal(0, (await Call("GET", "events/managed", other)).GetProperty("total").GetInt32());
        await Call("POST", $"events/{e}/cancel", owner);
        Assert.Equal("Cancelled", Status(await Call("GET", $"bookings/{Id(b)}", person)));
        Assert.Equal(JsonValueKind.Null, (await Call("GET", $"events/{e}", person)).GetProperty("meetingLink").ValueKind);
        await Book(e, person, expected: 409);
        Assert.Equal("EventCancelled", (await Call("GET", "notifications", person)).GetProperty("items")[0].GetProperty("kind").GetString());
    }
    [Fact]
    public async Task Concurrent_last_seat_has_one_confirmation_and_eleven_waiters()
    {
        var (_, e, _) = await Event(1);
        var people = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Person()));
        var replies = await Task.WhenAll(people.Select(p => Book(e, p)));
        Assert.Single(replies, b => Status(b) == "Confirmed");
        Assert.Equal(11, replies.Count(b => Status(b) == "Waitlisted"));
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        var rows = await db.Bookings.Where(b => b.EventId == e).ToListAsync();
        Assert.Equal(12, rows.Select(b => b.ParticipantId).Distinct().Count());
        Assert.Single(rows, b => b.Status == EventHub.Domain.Enums.BookingStatus.Confirmed);
        output.WriteLine("12 simultaneous HTTP requests, capacity 1: SQL Server persisted 1 confirmed and 11 waitlisted, 12 distinct participants.");
    }
    [Fact]
    public async Task Concurrent_cancellations_promote_exactly_the_first_two_once()
    {
        var (owner, e, _) = await Event(2);
        var people = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => Person()));
        var b = new List<JsonElement>();
        foreach (var p in people) b.Add(await Book(e, p));
        Assert.Equal("Waitlisted", Status(b[2]));
        await Task.WhenAll(Cancel(e, b[0], people[0]), Cancel(e, b[1], people[1]), Cancel(e, b[0], people[0]));
        var rows = (await Call("GET", $"events/{e}/participants", owner)).GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(new[] { "Cancelled", "Cancelled", "Confirmed", "Confirmed", "Waitlisted", "Waitlisted" }, rows.Select(Status));
        Assert.Equal(b.Select(Id), rows.Select(Id));
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();
        Assert.Equal(2, await db.Notifications.CountAsync(n => n.EventId == e && n.Kind == "WaitlistPromoted"));
        output.WriteLine("2 concurrent cancellations plus 1 duplicate: first 2 waiters promoted, 2 remaining, exactly 2 promotion notices.");
    }
    [Fact]
    public async Task Concurrent_duplicate_request_is_replayable_after_cancellation()
    {
        var (_, e, _) = await Event(1); var p = await Person(); var key = Guid.NewGuid();
        var replies = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Book(e, p, key)));
        Assert.Single(replies.Select(Id).Distinct());
        await Book(e, p, Guid.NewGuid(), 409);
        await Cancel(e, replies[0], p);
        Assert.Equal("Cancelled", Status(await Book(e, p, key)));
        var retry = await Book(e, p, Guid.NewGuid());
        Assert.NotEqual(Id(replies[0]), Id(retry));
        Assert.Equal(2, (await Call("GET", $"bookings/mine?eventId={e}", p)).GetProperty("total").GetInt32());
    }
    [Fact]
    public async Task Capacity_growth_promotes_and_reduction_preserves_bookings()
    {
        var (owner, e, input) = await Event(1); var first = await Person(); var second = await Person();
        await Book(e, first); var waiting = await Book(e, second);
        Assert.Equal(JsonValueKind.Null, (await Call("GET", $"events/{e}", second)).GetProperty("meetingLink").ValueKind);
        input["capacity"] = 2;
        await Call("PUT", $"events/{e}", owner, input);
        Assert.Equal("Confirmed", Status(await Call("GET", $"bookings/{Id(waiting)}", second)));
        input["capacity"] = 1;
        await Call("PUT", $"events/{e}", owner, input, 409);
    }
    [Fact]
    public async Task Waiting_cancellation_and_closed_deadline_do_not_promote()
    {
        var (owner, e, _) = await Event(1);
        var a = await Person(); var b = await Person(); var c = await Person();
        var seat = await Book(e, a); var wait = await Book(e, b); var next = await Book(e, c);
        await Cancel(e, seat, b, 403);
        await Cancel(e, wait, b);
        await SetTimes(e, 2, 3, -1);
        await Cancel(e, seat, a);
        await Book(e, b, expected: 409);
        Assert.Equal("Waitlisted", Status(await Call("GET", $"bookings/{Id(next)}", c)));
        Assert.Equal(0, (await Call("GET", $"events/{e}/attendance", owner)).GetProperty("confirmed").GetInt32());
    }
}
