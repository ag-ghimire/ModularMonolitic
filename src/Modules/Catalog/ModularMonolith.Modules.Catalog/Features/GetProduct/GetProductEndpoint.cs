using FastEndpoints;
using ModularMonolith.Modules.Catalog.Data;

namespace ModularMonolith.Modules.Catalog.Features.GetProduct;

public sealed class GetProductRequest
{
    public Guid Id { get; init; }
}

public sealed class GetProductResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class GetProductEndpoint : Endpoint<GetProductRequest, GetProductResponse>
{
    private readonly IProductRepository _repository;

    public GetProductEndpoint(IProductRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/catalog/products/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get a product by ID";
            s.Description = "Retrieves a single product from the Catalog module.";
        });
    }

    public override async Task HandleAsync(GetProductRequest req, CancellationToken ct)
    {
        var product = await _repository.GetByIdAsync(req.Id, ct);

        if (product is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(new GetProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Category = product.Category,
            StockQuantity = product.StockQuantity,
            CreatedAt = product.CreatedAt
        }, ct);
    }
}
