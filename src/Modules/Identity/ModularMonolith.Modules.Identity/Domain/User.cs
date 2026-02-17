namespace ModularMonolith.Modules.Identity.Domain;

public sealed class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
