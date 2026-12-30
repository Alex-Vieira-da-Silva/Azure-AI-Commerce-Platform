using AICommerce.Domain.Entities;
using AICommerce.Infrastructure.Repositories;
using Xunit;

namespace AICommerce.Tests.Infrastructure.Repositories;

public class InMemorySupplierRepositoryTests
{
    private readonly InMemorySupplierRepository _repository = new();

    private static Supplier CreateSupplier()
    {
        return new Supplier(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");
    }

    [Fact]
    public async Task AddAsync_ShouldAddSupplier_WhenSupplierIsValid()
    {
        // Arrange
        var supplier = CreateSupplier();

        // Act
        await _repository.AddAsync(supplier);

        // Assert
        var result = await _repository.GetByIdAsync(supplier.Id);

        Assert.NotNull(result);
        Assert.Equal(supplier.Id, result.Id);
        Assert.Equal(supplier.CompanyName, result.CompanyName);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllSuppliers()
    {
        // Arrange
        var supplier1 = CreateSupplier();

        var supplier2 = new Supplier(
            "Cloud Services LTDA",
            "Cloud Services",
            "98765432000199",
            "contact@cloudservices.com",
            "1155556666");

        await _repository.AddAsync(supplier1);
        await _repository.AddAsync(supplier2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Id == supplier1.Id);
        Assert.Contains(result, x => x.Id == supplier2.Id);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoSuppliersExist()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenSupplierDoesNotExist()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenSupplierAlreadyExists()
    {
        // Arrange
        var supplier = CreateSupplier();

        await _repository.AddAsync(supplier);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _repository.AddAsync(supplier));
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenSupplierIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _repository.AddAsync(null!));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateSupplier_WhenSupplierExists()
    {
        // Arrange
        var supplier = CreateSupplier();

        await _repository.AddAsync(supplier);

        supplier.Update(
            "Tech Solutions Brasil LTDA",
            "Tech Brasil",
            "12345678000199",
            "brasil@techsolutions.com",
            "1155556666");

        // Act
        await _repository.UpdateAsync(supplier);

        // Assert
        var result = await _repository.GetByIdAsync(supplier.Id);

        Assert.NotNull(result);
        Assert.Equal("Tech Solutions Brasil LTDA", result.CompanyName);
        Assert.Equal("Tech Brasil", result.TradeName);
        Assert.Equal("brasil@techsolutions.com", result.Email);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplier = CreateSupplier();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _repository.UpdateAsync(supplier));
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistSupplierDeactivation()
    {
        // Arrange
        var supplier = CreateSupplier();

        await _repository.AddAsync(supplier);

        supplier.Deactivate();

        // Act
        await _repository.UpdateAsync(supplier);

        // Assert
        var result = await _repository.GetByIdAsync(supplier.Id);

        Assert.NotNull(result);
        Assert.False(result.IsActive);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenSupplierExists()
    {
        // Arrange
        var supplier = CreateSupplier();

        await _repository.AddAsync(supplier);

        // Act
        var result = await _repository.DeleteAsync(supplier.Id);

        // Assert
        Assert.True(result);
        Assert.Null(await _repository.GetByIdAsync(supplier.Id));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenSupplierDoesNotExist()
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
        var supplier = CreateSupplier();

        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _repository.AddAsync(
                supplier,
                cancellationTokenSource.Token));
    }
}