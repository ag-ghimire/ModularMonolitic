using ModularMonolith.Infrastructure.Rest.Endpoints;
using ModularMonolith.Modules.Identity.Data;
using ModularMonolith.Modules.Identity.Domain;

namespace ModularMonolith.Modules.Identity.Features.RegisterUser;

public sealed class RegisterUserEndpoint : AutoConfiguredEndpoint<RegisterUserRequest, RegisterUserResponse>
{
    private readonly IUserRepository _repository;

    public RegisterUserEndpoint(IUserRepository repository)
    {
        _repository = repository;
    }

    public override async Task HandleAsync(RegisterUserRequest req, CancellationToken ct)
    {
        var user = new User
        {
            UserName = req.UserName,
            Email = req.Email,
            FullName = req.FullName
        };

        var created = await _repository.CreateAsync(user, ct);

        await Send.CreatedAtAsync<GetUser.GetUserEndpoint>(
            routeValues: new { Id = created.Id },
            responseBody: new RegisterUserResponse
            {
                Id = created.Id,
                UserName = created.UserName,
                Email = created.Email,
                FullName = created.FullName,
                CreatedAt = created.CreatedAt
            },
            cancellation: ct);
    }
}
