using System.Collections.Concurrent;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Domain.Entities;

namespace AICommerce.Infrastructure.Repositories;

public sealed class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();

    public Task<IReadOnlyCollection<Customer>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyCollection<Customer> customers = _customers.Values.ToList();

        return Task.FromResult(customers);
    }

    public Task<Customer?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _customers.TryGetValue(id, out var customer);

        return Task.FromResult(customer);
    }

    public Task AddAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(customer);

        if (!_customers.TryAdd(customer.Id, customer))
        {
            throw new InvalidOperationException(
                $"Customer with ID {customer.Id} already exists.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(customer);

        if (!_customers.ContainsKey(customer.Id))
        {
            throw new KeyNotFoundException(
                $"Customer with ID {customer.Id} was not found.");
        }

        _customers[customer.Id] = customer;

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var deleted = _customers.TryRemove(id, out _);

        return Task.FromResult(deleted);
    }
}
