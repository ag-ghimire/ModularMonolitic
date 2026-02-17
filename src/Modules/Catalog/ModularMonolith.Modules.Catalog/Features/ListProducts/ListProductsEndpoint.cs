using FastEndpoints;
using ModularMonolith.Modules.Catalog.Data;

namespace ModularMonolith.Modules.Catalog.Features.ListProducts;

public sealed class ListProductsResponse
{
    public IReadOnlyList<ProductDto> Products { get; init; } = [];
}

public sealed class ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
}

public sealed class ListProductsEndpoint : EndpointWithoutRequest<ListProductsResponse>
{
    private readonly IProductRepository _repository;

    public ListProductsEndpoint(IProductRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Get("/api/catalog/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List all products";
            s.Description = "Returns all products from the Catalog module.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var products = await _repository.GetAllAsync(ct);

        await Send.OkAsync(new ListProductsResponse
        {
            Products = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Category = p.Category,
                StockQuantity = p.StockQuantity
            }).ToList()
        }, ct);
    }
}
