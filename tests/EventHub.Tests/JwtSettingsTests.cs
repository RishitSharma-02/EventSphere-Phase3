using System.Security.Cryptography;
using EventHub.Infrastructure.Authentication;
using Xunit;

namespace EventHub.Tests;

public sealed class JwtSettingsTests
{
    [Theory]
    [InlineData(15, 32, true)]
    [InlineData(15, 16, false)]
    [InlineData(0, 48, false)]
    [InlineData(61, 48, false)]
    public void Signing_key_and_lifetime_are_validated(int minutes, int bytes, bool expected)
    {
        var settings = new JwtSettings { Issuer = "test", Audience = "web", LifetimeMinutes = minutes,
            SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(bytes)) };
        Assert.Equal(expected, settings.IsValid());
    }
}
