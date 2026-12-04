namespace EventHub.Application.Authentication;

public enum AccountFailure { InvalidInput, DuplicateEmail, InvalidCredentials }

public sealed class AccountException(AccountFailure reason, string message) : Exception(message)
{
    public AccountFailure Reason { get; } = reason;
}
