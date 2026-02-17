using System.Collections.Concurrent;
using FastEndpoints;
using ModularMonolith.Modules.Orders.Domain;
using Order = ModularMonolith.Modules.Orders.Domain.Order;
using OrderStatus = ModularMonolith.Modules.Orders.Domain.OrderStatus;

namespace ModularMonolith.Modules.Orders.Data;

[RegisterService<IOrderRepository>(LifeTime.Singleton)]
internal sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _orders.TryGetValue(id, out var order);
        return Task.FromResult(order);
    }

    public Task<IReadOnlyList<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default)
    {
        IReadOnlyList<Order> list = _orders.Values
            .Where(o => o.CustomerId == customerId)
            .ToList()
            .AsReadOnly();
        return Task.FromResult(list);
    }

    public Task<Order> CreateAsync(Order order, CancellationToken ct = default)
    {
        _orders[order.Id] = order;
        return Task.FromResult(order);
    }

    public Task<Order?> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default)
    {
        if (!_orders.TryGetValue(id, out var order))
            return Task.FromResult<Order?>(null);

        order.Status = status;
        return Task.FromResult<Order?>(order);
    }
}
