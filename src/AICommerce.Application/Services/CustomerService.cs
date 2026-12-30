using AICommerce.Application.DTOs.Customers;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Interfaces.Services;
using AICommerce.Domain.Entities;

namespace AICommerce.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyCollection<CustomerResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var customers = await _repository.GetAllAsync(
            cancellationToken);

        return customers
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<CustomerResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return customer is null
            ? null
            : MapToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = new Customer(
            request.Name,
            request.Email,
            request.Document,
            request.Phone ?? string.Empty);

        await _repository.AddAsync(
            customer,
            cancellationToken);

        return MapToResponse(customer);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
            return false;

        customer.Update(
            request.Name,
            request.Email,
            request.Document,
            request.Phone ?? string.Empty);

        await _repository.UpdateAsync(
            customer,
            cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _repository.DeleteAsync(
            id,
            cancellationToken);
    }

    public async Task<bool> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
            return false;

        customer.Activate();

        await _repository.UpdateAsync(
            customer,
            cancellationToken);

        return true;
    }

    public async Task<bool> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
            return false;

        customer.Deactivate();

        await _repository.UpdateAsync(
            customer,
            cancellationToken);

        return true;
    }

    private static CustomerResponse MapToResponse(Customer customer)
    {
        return new CustomerResponse(
            customer.Id,
            customer.Name,
            customer.Email,
            customer.Document,
            customer.Phone,
            customer.IsActive,
            customer.CreatedAt,
            customer.UpdatedAt);
    }
}