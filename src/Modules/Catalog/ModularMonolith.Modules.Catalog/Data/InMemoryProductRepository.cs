using System.Collections.Concurrent;
using FastEndpoints;
using ModularMonolith.Modules.Catalog.Domain;

namespace ModularMonolith.Modules.Catalog.Data;

[RegisterService<IProductRepository>(LifeTime.Singleton)]
internal sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<Product> list = _products.Values.ToList().AsReadOnly();
        return Task.FromResult(list);
    }

    public Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(Guid id, Action<Product> update, CancellationToken ct = default)
    {
        if (!_products.TryGetValue(id, out var product))
            return Task.FromResult<Product?>(null);

        update(product);
        return Task.FromResult<Product?>(product);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(_products.TryRemove(id, out _));
    }
}
