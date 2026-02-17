namespace ModularMonolith.Modules.Identity.Features.RegisterUser;

public sealed class RegisterUserRequest
{
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
}
