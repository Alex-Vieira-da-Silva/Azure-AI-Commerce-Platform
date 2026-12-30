using AICommerce.Application.DTOs.Customers;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Services;
using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Moq;
using Xunit;

namespace AICommerce.Tests.Application.Services;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repositoryMock;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _repositoryMock = new Mock<ICustomerRepository>();
        _service = new CustomerService(_repositoryMock.Object);
    }

    private static Customer CreateCustomer() =>
        new("Alex Vieira", "alex@example.com", "12345678900", "11999999999");

    [Fact]
    public async Task GetAllAsync_ShouldReturnCustomers()
    {
        var customers = new List<Customer>
        {
            CreateCustomer(),
            new("Maria Silva", "maria@example.com", "98765432100", "11888888888")
        };

        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(customers);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection()
    {
        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Customer>());

        Assert.Empty(await _service.GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCustomer()
    {
        var customer = CreateCustomer();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var result = await _service.GetByIdAsync(customer.Id);

        Assert.NotNull(result);
        Assert.Equal(customer.Id, result.Id);
        Assert.Equal(customer.Name, result.Name);
        Assert.Equal(customer.Email, result.Email);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        Assert.Null(await _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateCustomer()
    {
        var request = new CreateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");

        _repositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Email, result.Email);
        Assert.True(result.IsActive);

        _repositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task CreateAsync_ShouldThrow_WhenNameIsInvalid(string? name)
    {
        var request = new CreateCustomerRequest(
            name!,
            "alex@example.com",
            "12345678900",
            "11999999999");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("name", exception.FieldName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid-email")]
    public async Task CreateAsync_ShouldThrow_WhenEmailIsInvalid(string? email)
    {
        var request = new CreateCustomerRequest(
            "Alex Vieira",
            email!,
            "12345678900",
            "11999999999");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("email", exception.FieldName);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDocumentIsEmpty()
    {
        var request = new CreateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "",
            "11999999999");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("document", exception.FieldName);
    }

    [Fact]
    public async Task CreateAsync_ShouldAcceptNullPhone()
    {
        var request = new CreateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            null);

        _repositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(request);

        Assert.Equal(string.Empty, result.Phone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateCustomer()
    {
        var customer = CreateCustomer();

        var request = new UpdateCustomerRequest(
            "Alex Atualizado",
            "alex.updated@example.com",
            "12345678900",
            "11888888888");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(customer.Id, request);

        Assert.True(result);
        Assert.Equal("Alex Atualizado", customer.Name);
        Assert.Equal("alex.updated@example.com", customer.Email);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        var request = new UpdateCustomerRequest(
            "Alex",
            "alex@example.com",
            "12345678900",
            "11999999999");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        Assert.False(await _service.UpdateAsync(id, request));
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotPersist_WhenEmailIsInvalid()
    {
        var customer = CreateCustomer();

        var request = new UpdateCustomerRequest(
            "Alex Atualizado",
            "invalid-email",
            "12345678900",
            "11888888888");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.UpdateAsync(customer.Id, request));

        Assert.Equal("email", exception.FieldName);
        Assert.Equal("Alex Vieira", customer.Name);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_ShouldReturnRepositoryResult(bool deleted)
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.DeleteAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(deleted);

        Assert.Equal(deleted, await _service.DeleteAsync(id));
    }

    [Fact]
    public async Task ActivateAsync_ShouldActivateCustomer()
    {
        var customer = CreateCustomer();
        customer.Deactivate();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Assert.True(await _service.ActivateAsync(customer.Id));
        Assert.True(customer.IsActive);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                customer,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateCustomer()
    {
        var customer = CreateCustomer();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Assert.True(await _service.DeactivateAsync(customer.Id));
        Assert.False(customer.IsActive);
    }

    [Fact]
    public async Task ActivateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        Assert.False(await _service.ActivateAsync(id));
    }

    [Fact]
    public async Task DeactivateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        Assert.False(await _service.DeactivateAsync(id));
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenRepositoryIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new CustomerService(null!));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateAsync(null!));
    }
}