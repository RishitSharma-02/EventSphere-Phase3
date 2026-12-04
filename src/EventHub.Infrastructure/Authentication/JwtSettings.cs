using Microsoft.IdentityModel.Tokens;

namespace EventHub.Infrastructure.Authentication;

public sealed class JwtSettings
{
    public string Issuer { get; init; } = "";
    public string Audience { get; init; } = "";
    public string SigningKey { get; init; } = "";
    public int LifetimeMinutes { get; init; } = 15;

    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience) ||
            LifetimeMinutes is < 1 or > 60) return false;
        try { return Convert.FromBase64String(SigningKey).Length >= 32; }
        catch (FormatException) { return false; }
    }

    internal SymmetricSecurityKey Key() => new(Convert.FromBase64String(SigningKey));
}
