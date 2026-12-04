namespace EventHub.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
}
