using ModularMonolith.Modules.Orders.Domain;

namespace ModularMonolith.Modules.Orders.Data;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task<Order> CreateAsync(Order order, CancellationToken ct = default);
    Task<Order?> UpdateStatusAsync(Guid id, OrderStatus status, CancellationToken ct = default);
}
