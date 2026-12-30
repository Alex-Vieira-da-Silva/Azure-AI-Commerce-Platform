using AICommerce.Domain.Entities;
using AICommerce.Infrastructure.Repositories;
using Xunit;

namespace AICommerce.Tests.Infrastructure.Repositories;

public class InMemoryCustomerRepositoryTests
{
    private readonly InMemoryCustomerRepository _repository = new();

    private static Customer CreateCustomer()
    {
        return new Customer(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");
    }

    [Fact]
    public async Task AddAsync_ShouldAddCustomer_WhenCustomerIsValid()
    {
        // Arrange
        var customer = CreateCustomer();

        // Act
        await _repository.AddAsync(customer);

        // Assert
        var result = await _repository.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal(customer.Id, result.Id);
        Assert.Equal(customer.Name, result.Name);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCustomers()
    {
        // Arrange
        var customer1 = CreateCustomer();

        var customer2 = new Customer(
            "Maria Silva",
            "maria@example.com",
            "98765432100",
            "11888888888");

        await _repository.AddAsync(customer1);
        await _repository.AddAsync(customer2);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, x => x.Id == customer1.Id);
        Assert.Contains(result, x => x.Id == customer2.Id);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoCustomersExist()
    {
        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenCustomerDoesNotExist()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenCustomerAlreadyExists()
    {
        // Arrange
        var customer = CreateCustomer();

        await _repository.AddAsync(customer);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _repository.AddAsync(customer));
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenCustomerIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _repository.AddAsync(null!));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateCustomer_WhenCustomerExists()
    {
        // Arrange
        var customer = CreateCustomer();

        await _repository.AddAsync(customer);

        customer.Update(
            "Alex Vieira Atualizado",
            "alex.updated@example.com",
            "12345678900",
            "11888888888");

        // Act
        await _repository.UpdateAsync(customer);

        // Assert
        var result = await _repository.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal("Alex Vieira Atualizado", result.Name);
        Assert.Equal("alex.updated@example.com", result.Email);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customer = CreateCustomer();

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _repository.UpdateAsync(customer));
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistCustomerDeactivation()
    {
        // Arrange
        var customer = CreateCustomer();

        await _repository.AddAsync(customer);

        customer.Deactivate();

        // Act
        await _repository.UpdateAsync(customer);

        // Assert
        var result = await _repository.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.False(result.IsActive);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenCustomerExists()
    {
        // Arrange
        var customer = CreateCustomer();

        await _repository.AddAsync(customer);

        // Act
        var result = await _repository.DeleteAsync(customer.Id);

        // Assert
        Assert.True(result);
        Assert.Null(await _repository.GetByIdAsync(customer.Id));
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenCustomerDoesNotExist()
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
        var customer = CreateCustomer();

        using var cancellationTokenSource = new CancellationTokenSource();

        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            _repository.AddAsync(
                customer,
                cancellationTokenSource.Token));
    }
}