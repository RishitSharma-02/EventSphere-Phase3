using EventHub.Application.Authentication;
using EventHub.Application.Operations;
using EventHub.Domain.Constants;
using EventHub.Infrastructure.Data;
using EventHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Operations;

public sealed class AccountAdministration(EventHubDbContext db, UserManager<AppUser> users)
{
    public Task<Page<UserView>> List(UserQuery q, CancellationToken ct) =>
        db.Users.Where(u => q.Search == null || u.Email!.Contains(q.Search) || u.DisplayName.Contains(q.Search))
            .Where(u => !q.IsActive.HasValue || u.IsActive == q.IsActive)
            .Where(u => q.Role == null || (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id
                where ur.UserId == u.Id && r.Name == q.Role select ur.UserId).Any())
            .OrderBy(u => u.Email).ThenBy(u => u.Id).Select(u => new UserView(u.Id, u.Email!, u.DisplayName, u.IsActive,
                (from ur in db.UserRoles join r in db.Roles on ur.RoleId equals r.Id where ur.UserId == u.Id select r.Name!).ToList())).ReadPage(q, ct);
    public async Task<UserView> CreateOrganiser(RegisterRequest input, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var user = new AppUser { Id = Guid.NewGuid(), UserName = input.Email.Trim(), Email = input.Email.Trim(), DisplayName = input.DisplayName.Trim() };
        Check(await users.CreateAsync(user, input.Password));
        Check(await users.AddToRoleAsync(user, Roles.Organiser));
        await tx.CommitAsync(ct);
        return new(user.Id, user.Email, user.DisplayName, user.IsActive, [Roles.Organiser]);
    }
    public async Task<UserView> Profile(Guid id, ProfileInput input)
    {
        var u = await users.FindByIdAsync(id.ToString()) ?? throw RuleException.Missing();
        u.DisplayName = input.DisplayName.Trim();
        Check(await users.UpdateAsync(u));
        return new(u.Id, u.Email!, u.DisplayName, u.IsActive, [.. await users.GetRolesAsync(u)]);
    }
    public async Task<UserView> Change(Actor caller, Guid id, string? role, bool? active, CancellationToken ct)
    {
        if (role != null && !Roles.All.Contains(role)) throw RuleException.Invalid("Unknown role.");
        if (id == caller.Id && (active == false || role != null && role != Roles.SuperAdmin)) throw RuleException.Conflict("An administrator cannot revoke their own access.");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Settings.FromSqlRaw("SELECT * FROM Settings WITH (UPDLOCK,HOLDLOCK) WHERE Id=1").AsNoTracking().SingleAsync(ct);
        if (!await (from u in db.Users
                    join ur in db.UserRoles on u.Id equals ur.UserId
                    join r in db.Roles on ur.RoleId equals r.Id
                    where u.Id == caller.Id && u.IsActive && r.Name == Roles.SuperAdmin
                    select u.Id).AnyAsync(ct)) throw RuleException.Denied();
        var user = await users.FindByIdAsync(id.ToString()) ?? throw RuleException.Missing();
        var current = await users.GetRolesAsync(user);
        if (role != null && !(current.Count == 1 && current[0] == role))
        {
            Check(await users.RemoveFromRolesAsync(user, current));
            Check(await users.AddToRoleAsync(user, role));
        }
        if (active.HasValue) user.IsActive = active.Value;
        Check(await users.UpdateSecurityStampAsync(user));
        await tx.CommitAsync(ct);
        return new(id, user.Email!, user.DisplayName, user.IsActive, [.. await users.GetRolesAsync(user)]);
    }
    public Task<SettingsInput> Settings(CancellationToken ct) => db.Settings.Select(s => new SettingsInput(s.ReminderLeadHours)).SingleAsync(ct);
    public async Task<SettingsInput> Settings(SettingsInput input, CancellationToken ct)
    {
        await db.Settings.ExecuteUpdateAsync(s => s.SetProperty(x => x.ReminderLeadHours, input.ReminderLeadHours), ct);
        return input;
    }
    internal static void Check(IdentityResult result)
    {
        if (result.Succeeded) return;
        if (result.Errors.Any(e => e.Code.StartsWith("Duplicate") || e.Code == "ConcurrencyFailure")) throw RuleException.Conflict("Account already exists or was modified.");
        throw RuleException.Invalid("Account validation failed.");
    }
}
