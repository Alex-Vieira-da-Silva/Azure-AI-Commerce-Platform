using AICommerce.Domain.Entities;
using AICommerce.Infrastructure.Repositories;
using Xunit;

namespace AICommerce.Tests.Infrastructure.Repositories;

public class InMemoryProductRepositoryTests
{
    private readonly InMemoryProductRepository _repository = new();

    private static Product CreateProduct()
    {
        return new Product(
            "Notebook Dell",
            "Notebook 16GB RAM",
            4500m,
            "Electronics");
    }

    [Fact]
    public async Task AddAsync_ShouldAddProduct_WhenProductIsValid()
    {
        // Arrange
        var product = CreateProduct();

        // Act
        await _repository.AddAsync(product);

        // Assert
        var result = await _repository.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var product1 = CreateProduct();

        var product2 = new Product(
            "Mouse Logitech",
            "Wireless Mouse",
            150m,
            "Accessories");

        await _repository.AddAsync(product1);
        await _repository.AddAsync(product2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Id == product1.Id);
        Assert.Contains(result, x => x.Id == product2.Id);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoProductsExist()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenProductAlreadyExists()
    {
        // Arrange
        var product = CreateProduct();

        await _repository.AddAsync(product);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _repository.AddAsync(product));
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenProductIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _repository.AddAsync(null!));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct_WhenProductExists()
    {
        // Arrange
        var product = CreateProduct();

        await _repository.AddAsync(product);

        product.Update(
            "Notebook Dell Pro",
            "Notebook 32GB RAM",
            5500m,
            "Computers");

        // Act
        await _repository.UpdateAsync(product);

        // Assert
        var result = await _repository.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal("Notebook Dell Pro", result.Name);
        Assert.Equal(5500m, result.Price);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        // Arrange
        var product = CreateProduct();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _repository.UpdateAsync(product));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenProductExists()
    {
        // Arrange
        var product = CreateProduct();

        await _repository.AddAsync(product);

        // Act
        var result = await _repository.DeleteAsync(product.Id);

        // Assert
        Assert.True(result);
        Assert.Null(await _repository.GetByIdAsync(product.Id));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Act
        var result = await _repository.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_ShouldThrow_WhenCancellationIsRequested()
    {
        // Arrange
        var product = CreateProduct();

        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _repository.AddAsync(
                product,
                cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetAllAsync_ShouldThrow_WhenCancellationIsRequested()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _repository.GetAllAsync(cancellationTokenSource.Token));
    }
}