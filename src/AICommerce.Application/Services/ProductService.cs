using AICommerce.Application.DTOs.Products;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Interfaces.Services;
using AICommerce.Domain.Entities;

namespace AICommerce.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository
            ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyCollection<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        return products
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<ProductResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return product is null
            ? null
            : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = new Product(
            request.Name,
            request.Description ?? string.Empty,
            request.Price,
            request.Category);

        await _repository.AddAsync(
            product,
            cancellationToken);

        return MapToResponse(product);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
            return false;

        product.Update(
            request.Name,
            request.Description ?? string.Empty,
            request.Price,
            request.Category);

        await _repository.UpdateAsync(
            product,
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

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Category,
            product.CreatedAt,
            product.UpdatedAt);
    }
}