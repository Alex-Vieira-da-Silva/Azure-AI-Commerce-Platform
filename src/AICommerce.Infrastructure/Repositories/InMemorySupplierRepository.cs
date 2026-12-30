using System.Collections.Concurrent;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Domain.Entities;

namespace AICommerce.Infrastructure.Repositories;

public sealed class InMemorySupplierRepository : ISupplierRepository
{
    private readonly ConcurrentDictionary<Guid, Supplier> _suppliers = new();

    public Task<IReadOnlyCollection<Supplier>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyCollection<Supplier> suppliers = _suppliers.Values.ToList();

        return Task.FromResult(suppliers);
    }

    public Task<Supplier?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _suppliers.TryGetValue(id, out var supplier);

        return Task.FromResult(supplier);
    }

    public Task AddAsync(
        Supplier supplier,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(supplier);

        if (!_suppliers.TryAdd(supplier.Id, supplier))
        {
            throw new InvalidOperationException(
                $"Supplier with ID {supplier.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        Supplier supplier,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(supplier);

        if (!_suppliers.ContainsKey(supplier.Id))
        {
            throw new KeyNotFoundException(
                $"Supplier with ID {supplier.Id} was not found.");
        }

        _suppliers[supplier.Id] = supplier;

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var deleted = _suppliers.TryRemove(id, out _);

        return Task.FromResult(deleted);
    }
}
