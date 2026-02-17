using ModularMonolith.Infrastructure.Rest.Endpoints;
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

public sealed class ListUsersEndpoint : AutoConfiguredEndpointWithoutRequest<ListUsersResponse>
{
    private readonly IUserRepository _repository;

    public ListUsersEndpoint(IUserRepository repository)
    {
        _repository = repository;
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
