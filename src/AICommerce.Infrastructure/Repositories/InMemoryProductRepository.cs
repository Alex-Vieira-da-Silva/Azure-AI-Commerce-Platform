using System.Collections.Concurrent;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Domain.Entities;

namespace AICommerce.Infrastructure.Repositories;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Task<IReadOnlyCollection<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyCollection<Product> products = _products.Values.ToList();

        return Task.FromResult(products);
    }

    public Task<Product?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _products.TryGetValue(id, out var product);

        return Task.FromResult(product);
    }

    public Task AddAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(product);

        if (!_products.TryAdd(product.Id, product))
        {
            throw new InvalidOperationException(
                $"Product with ID {product.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(product);

        if (!_products.ContainsKey(product.Id))
        {
            throw new KeyNotFoundException(
                $"Product with ID {product.Id} was not found.");
        }

        _products[product.Id] = product;

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var deleted = _products.TryRemove(id, out _);

        return Task.FromResult(deleted);
    }
}