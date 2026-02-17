using FastEndpoints;
using ModularMonolith.Modules.Identity.Data;
using ModularMonolith.Modules.Identity.Domain;

namespace ModularMonolith.Modules.Identity.Features.RegisterUser;

public sealed class RegisterUserEndpoint : Endpoint<RegisterUserRequest, RegisterUserResponse>
{
    private readonly IUserRepository _repository;

    public RegisterUserEndpoint(IUserRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Post("/api/identity/users");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Register a new user";
            s.Description = "Creates a new user account in the Identity module.";
        });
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
