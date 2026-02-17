using FastEndpoints;
using FluentValidation;
using ModularMonolith.Modules.Catalog.Data;
using ModularMonolith.Modules.Catalog.Domain;

namespace ModularMonolith.Modules.Catalog.Features.CreateProduct;

public sealed class CreateProductRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
    public int StockQuantity { get; init; }
}

public sealed class CreateProductResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Category { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class CreateProductValidator : Validator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Product name is required.");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than zero.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("Category is required.");
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
    }
}

public sealed class CreateProductEndpoint : Endpoint<CreateProductRequest, CreateProductResponse>
{
    private readonly IProductRepository _repository;

    public CreateProductEndpoint(IProductRepository repository)
    {
        _repository = repository;
    }

    public override void Configure()
    {
        Post("/api/catalog/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create a new product";
            s.Description = "Adds a new product to the Catalog module.";
        });
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var product = new Product
        {
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            Category = req.Category,
            StockQuantity = req.StockQuantity
        };

        var created = await _repository.CreateAsync(product, ct);

        await Send.CreatedAtAsync<GetProduct.GetProductEndpoint>(
            routeValues: new { Id = created.Id },
            responseBody: new CreateProductResponse
            {
                Id = created.Id,
                Name = created.Name,
                Price = created.Price,
                Category = created.Category,
                CreatedAt = created.CreatedAt
            },
            cancellation: ct);
    }
}
