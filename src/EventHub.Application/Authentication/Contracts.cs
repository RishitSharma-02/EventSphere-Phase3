using System.ComponentModel.DataAnnotations;

namespace EventHub.Application.Authentication;

public sealed class RegisterRequest
{
    [Required, StringLength(100)] public required string DisplayName { get; init; }
    [Required, EmailAddress, StringLength(256)] public required string Email { get; init; }
    [Required, StringLength(128, MinimumLength = 12)] public required string Password { get; init; }
}

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(256)] public required string Email { get; init; }
    [Required, StringLength(128)] public required string Password { get; init; }
}

public sealed record AccountInfo(Guid Id, string DisplayName, string Email, IList<string> Roles);
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, AccountInfo User);

public interface IAccountService
{
    Task<AccountInfo> RegisterAsync(RegisterRequest input, CancellationToken cancellation);
    Task<LoginResponse> LoginAsync(LoginRequest input);
    Task<AccountInfo> GetAsync(Guid userId);
    Task SignOutEverywhereAsync(Guid userId);
}
