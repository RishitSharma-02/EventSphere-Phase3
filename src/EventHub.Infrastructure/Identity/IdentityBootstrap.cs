using System.Data;
using EventHub.Domain.Constants;
using EventHub.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EventHub.Infrastructure.Identity;

public static class IdentityBootstrap
{
    public static async Task InitializeAsync(EventHubDbContext db, RoleManager<IdentityRole<Guid>> roles,
        UserManager<AppUser> users, IConfiguration config, bool development)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        foreach (var role in Roles.All)
            if (!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole<Guid>(role)));

        if (config.GetValue<bool>("DevelopmentSeed:Enabled"))
        {
            if (!development) throw new InvalidOperationException("Development seed requires the Development environment.");
            await SeedAsync("Admin", Roles.SuperAdmin);
            await SeedAsync("Organiser", Roles.Organiser);
            await SeedAsync("Participant", Roles.Participant);
        }
        await tx.CommitAsync();

        async Task SeedAsync(string slot, string role)
        {
            var section = config.GetSection($"DevelopmentSeed:{slot}");
            var email = section["Email"] ?? throw new InvalidOperationException($"Missing {slot} seed email.");
            var existing = await users.FindByEmailAsync(email);
            if (existing is not null)
            {
                // Never elevate or reset an existing account based on an email match.
                if (!(await users.GetRolesAsync(existing)).SequenceEqual([role]))
                    throw new InvalidOperationException($"Conflicting existing account for {slot}.");
                return;
            }
            var password = section["Password"] ?? throw new InvalidOperationException($"Missing {slot} seed password.");
            var user = new AppUser { UserName = email, Email = email, DisplayName = $"Development {slot}" };
            Check(await users.CreateAsync(user, password));
            Check(await users.AddToRoleAsync(user, role));
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException("Identity setup failed: " +
            string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
