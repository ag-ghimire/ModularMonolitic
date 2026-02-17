using FastEndpoints;
using ModularMonolith.Modules.Orders.Data;

namespace ModularMonolith.Modules.Orders.Features.GetOrder;

public sealed class GetOrderRequest
{
    public Guid Id { get; init; }
}

public sealed class GetOrderResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public List<OrderItemDto> Items { get; init; } = [];
    public DateTime CreatedAt { get; init; }
}

public sealed class OrderItemDto
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public sealed class GetOrderEndpoint : Endpoint<GetOrderRequest, GetOrderResponse>
{
    private readonly IOrderRepository _repository;

    public GetOrderEndpoint(IOrderRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/orders/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get an order by ID";
            s.Description = "Retrieves a single order from the Orders module.";
        });
    }

    public override async Task HandleAsync(GetOrderRequest req, CancellationToken ct)
    {
        var order = await _repository.GetByIdAsync(req.Id, ct);

        if (order is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(new GetOrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            CreatedAt = order.CreatedAt
        }, ct);
    }
}
