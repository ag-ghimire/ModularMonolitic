using ModularMonolith.Infrastructure.Rest.Endpoints;
using ModularMonolith.Modules.Identity.Data;

namespace ModularMonolith.Modules.Identity.Features.GetUser;

public sealed class GetUserEndpoint : AutoConfiguredEndpoint<GetUserRequest, GetUserResponse>
{
    private readonly IUserRepository _repository;

    public GetUserEndpoint(IUserRepository repository)
    {
        _repository = repository;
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
