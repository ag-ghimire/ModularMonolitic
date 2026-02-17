using FastEndpoints;
using ModularMonolith.Modules.Identity.Data;

namespace ModularMonolith.Modules.Identity.Features.GetUser;

public sealed class GetUserEndpoint : Endpoint<GetUserRequest, GetUserResponse>
{
    private readonly IUserRepository _repository;

    public GetUserEndpoint(IUserRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/identity/users/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get a user by ID";
            s.Description = "Retrieves a user from the Identity module by their unique ID.";
        });
    }

    public override async Task HandleAsync(GetUserRequest req, CancellationToken ct)
    {
        var user = await _repository.GetByIdAsync(req.Id, ct);

        if (user is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(new GetUserResponse
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt
        }, ct);
    }
}
