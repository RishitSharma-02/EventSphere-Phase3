using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EventHub.Application.Authentication;
using EventHub.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EventHub.Infrastructure.Authentication;

internal sealed class TokenIssuer(IOptions<JwtSettings> options, TimeProvider clock)
{
    internal static string SessionVersion(string stamp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(stamp)));

    public LoginResponse Issue(AppUser user, AccountInfo profile)
    {
        var config = options.Value;
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(config.LifetimeMinutes);
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("jti", Guid.NewGuid().ToString()),
            new("iat", now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new("session_version", SessionVersion(user.SecurityStamp!))
        };
        claims.AddRange(profile.Roles.Select(role => new Claim("role", role)));
        var jwt = new JwtSecurityToken(config.Issuer, config.Audience, claims, now.UtcDateTime,
            expires.UtcDateTime, new SigningCredentials(config.Key(), SecurityAlgorithms.HmacSha256));
        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(jwt), expires, profile);
    }
}
