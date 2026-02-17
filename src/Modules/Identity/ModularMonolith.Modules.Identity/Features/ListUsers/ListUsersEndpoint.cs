using FastEndpoints;
using ModularMonolith.Modules.Identity.Data;

namespace ModularMonolith.Modules.Identity.Features.ListUsers;

public sealed class ListUsersResponse
{
    public IReadOnlyList<UserDto> Users { get; init; } = [];
}

public sealed class UserDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
}

public sealed class ListUsersEndpoint : EndpointWithoutRequest<ListUsersResponse>
{
    private readonly IUserRepository _repository;

    public ListUsersEndpoint(IUserRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/identity/users");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List all users";
            s.Description = "Returns all registered users from the Identity module.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var users = await _repository.GetAllAsync(ct);

        await Send.OkAsync(new ListUsersResponse
        {
            Users = users.Select(u => new UserDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                FullName = u.FullName
            }).ToList()
        }, ct);
    }
}
