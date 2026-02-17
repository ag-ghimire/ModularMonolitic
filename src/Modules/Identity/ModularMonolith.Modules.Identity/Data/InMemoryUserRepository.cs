using System.Collections.Concurrent;
using FastEndpoints;
using ModularMonolith.Modules.Identity.Domain;

namespace ModularMonolith.Modules.Identity.Data;

[RegisterService<IUserRepository>(LifeTime.Singleton)]
internal sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _users = new();

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _users.TryGetValue(id, out var user);
        return Task.FromResult(user);
    }

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<User> list = _users.Values.ToList().AsReadOnly();
        return Task.FromResult(list);
    }

    public Task<User> CreateAsync(User user, CancellationToken ct = default)
    {
        _users[user.Id] = user;
        return Task.FromResult(user);
    }
}
