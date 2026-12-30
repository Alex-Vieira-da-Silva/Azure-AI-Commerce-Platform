using AICommerce.Application.DTOs.Suppliers;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Interfaces.Services;
using AICommerce.Domain.Entities;

namespace AICommerce.Application.Services;

public sealed class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyCollection<SupplierResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var suppliers = await _repository.GetAllAsync(
            cancellationToken);

        return suppliers
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<SupplierResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var supplier = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return supplier is null
            ? null
            : MapToResponse(supplier);
    }

    public async Task<SupplierResponse> CreateAsync(
        CreateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var supplier = new Supplier(
            request.CompanyName,
            request.TradeName ?? string.Empty,
            request.Document,
            request.Email,
            request.Phone ?? string.Empty);

        await _repository.AddAsync(
            supplier,
            cancellationToken);

        return MapToResponse(supplier);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateSupplierRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var supplier = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (supplier is null)
            return false;

        supplier.Update(
            request.CompanyName,
            request.TradeName ?? string.Empty,
            request.Document,
            request.Email,
            request.Phone ?? string.Empty);

        await _repository.UpdateAsync(
            supplier,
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
        var supplier = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (supplier is null)
            return false;

        supplier.Activate();

        await _repository.UpdateAsync(
            supplier,
            cancellationToken);

        return true;
    }

    public async Task<bool> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var supplier = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (supplier is null)
            return false;

        supplier.Deactivate();

        await _repository.UpdateAsync(
            supplier,
            cancellationToken);

        return true;
    }

    private static SupplierResponse MapToResponse(Supplier supplier)
    {
        return new SupplierResponse(
            supplier.Id,
            supplier.CompanyName,
            supplier.TradeName,
            supplier.Document,
            supplier.Email,
            supplier.Phone,
            supplier.IsActive,
            supplier.CreatedAt,
            supplier.UpdatedAt);
    }
}
