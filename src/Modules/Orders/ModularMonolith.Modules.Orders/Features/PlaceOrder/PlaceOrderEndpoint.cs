using FastEndpoints;
using FluentValidation;
using ModularMonolith.Modules.Orders.Data;
using ModularMonolith.Modules.Orders.Domain;
using Order = ModularMonolith.Modules.Orders.Domain.Order;
using OrderItem = ModularMonolith.Modules.Orders.Domain.OrderItem;

namespace ModularMonolith.Modules.Orders.Features.PlaceOrder;

public sealed class PlaceOrderRequest
{
    public Guid CustomerId { get; init; }
    public List<OrderItemRequest> Items { get; init; } = [];
}

public sealed class OrderItemRequest
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public sealed class PlaceOrderResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class PlaceOrderValidator : Validator<PlaceOrderRequest>
{
    public PlaceOrderValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("Customer ID is required.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId).NotEmpty();
            item.RuleFor(x => x.Quantity).GreaterThan(0);
            item.RuleFor(x => x.UnitPrice).GreaterThan(0);
        });
    }
}

public sealed class PlaceOrderEndpoint : Endpoint<PlaceOrderRequest, PlaceOrderResponse>
{
    private readonly IOrderRepository _repository;

    public PlaceOrderEndpoint(IOrderRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Post("/api/orders");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Place a new order";
            s.Description = "Creates a new order in the Orders module.";
        });
    }

    public override async Task HandleAsync(PlaceOrderRequest req, CancellationToken ct)
    {
        var order = new Order
        {
            CustomerId = req.CustomerId,
            Items = req.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        var created = await _repository.CreateAsync(order, ct);

        await Send.CreatedAtAsync<GetOrder.GetOrderEndpoint>(
            routeValues: new { Id = created.Id },
            responseBody: new PlaceOrderResponse
            {
                Id = created.Id,
                CustomerId = created.CustomerId,
                TotalAmount = created.TotalAmount,
                Status = created.Status.ToString(),
                CreatedAt = created.CreatedAt
            },
            cancellation: ct);
    }
}
