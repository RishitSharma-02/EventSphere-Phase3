namespace EventHub.Domain.Constants;

public static class Roles
{
    public const string SuperAdmin = "Super Admin";
    public const string Organiser = "Event Organiser";
    public const string Participant = "Participant";
    public static IReadOnlyList<string> All { get; } = [SuperAdmin, Organiser, Participant];
}
