using FastEndpoints;
using ModularMonolith.Modules.Orders.Data;

namespace ModularMonolith.Modules.Orders.Features.ListCustomerOrders;

public sealed class ListCustomerOrdersRequest
{
    public Guid CustomerId { get; init; }
}

public sealed class ListCustomerOrdersResponse
{
    public IReadOnlyList<OrderSummaryDto> Orders { get; init; } = [];
}

public sealed class OrderSummaryDto
{
    public Guid Id { get; init; }
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public int ItemCount { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class ListCustomerOrdersEndpoint : Endpoint<ListCustomerOrdersRequest, ListCustomerOrdersResponse>
{
    private readonly IOrderRepository _repository;

    public ListCustomerOrdersEndpoint(IOrderRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/orders/customer/{CustomerId}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List orders for a customer";
            s.Description = "Returns all orders placed by a specific customer.";
        });
    }

    public override async Task HandleAsync(ListCustomerOrdersRequest req, CancellationToken ct)
    {
        var orders = await _repository.GetByCustomerIdAsync(req.CustomerId, ct);

        await Send.OkAsync(new ListCustomerOrdersResponse
        {
            Orders = orders.Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                ItemCount = o.Items.Count,
                CreatedAt = o.CreatedAt
            }).ToList()
        }, ct);
    }
}
