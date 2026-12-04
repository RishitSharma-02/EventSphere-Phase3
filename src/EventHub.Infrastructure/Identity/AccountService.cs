using EventHub.Application.Authentication;
using EventHub.Domain.Constants;
using EventHub.Infrastructure.Authentication;
using EventHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infrastructure.Identity;

internal sealed class AccountService(UserManager<AppUser> users, SignInManager<AppUser> signIn,
    EventHubDbContext db, TokenIssuer tokens) : IAccountService
{
    public async Task<AccountInfo> RegisterAsync(RegisterRequest input, CancellationToken cancellation)
    {
        string email = input.Email.Trim();
        var user = new AppUser { DisplayName = input.DisplayName.Trim(), UserName = email, Email = email };
        await using var transaction = await db.Database.BeginTransactionAsync(cancellation);
        try
        {
            var result = await users.CreateAsync(user, input.Password);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName")) throw Duplicate();
                throw new AccountException(AccountFailure.InvalidInput, string.Join(" ", result.Errors.Select(e => e.Description)));
            }
            var assignment = await users.AddToRoleAsync(user, Roles.Participant);
            if (!assignment.Succeeded) throw new InvalidOperationException("Participant assignment failed.");
            await transaction.CommitAsync(cancellation);
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw Duplicate();
        }
        return new AccountInfo(user.Id, user.DisplayName, email, [Roles.Participant]);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest input)
    {
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is null || !user.IsActive) throw Denied();
        var result = await signIn.CheckPasswordSignInAsync(user, input.Password, lockoutOnFailure: true);
        if (!result.Succeeded) throw Denied();
        var profile = await ProfileAsync(user);
        if (!profile.Roles.Any(Roles.All.Contains)) throw Denied();
        return tokens.Issue(user, profile);
    }

    public async Task<AccountInfo> GetAsync(Guid userId) =>
        await ProfileAsync(await FindAsync(userId));

    public async Task SignOutEverywhereAsync(Guid userId)
    {
        var result = await users.UpdateSecurityStampAsync(await FindAsync(userId));
        if (!result.Succeeded) throw new InvalidOperationException("Session revocation failed.");
    }

    private async Task<AppUser> FindAsync(Guid id) => await users.FindByIdAsync(id.ToString()) ?? throw Denied();
    private async Task<AccountInfo> ProfileAsync(AppUser user) =>
        new(user.Id, user.DisplayName, user.Email!, await users.GetRolesAsync(user));
    private static AccountException Duplicate() => new(AccountFailure.DuplicateEmail, "An account with this email already exists.");
    private static AccountException Denied() => new(AccountFailure.InvalidCredentials, "Sign-in was unsuccessful.");
}
