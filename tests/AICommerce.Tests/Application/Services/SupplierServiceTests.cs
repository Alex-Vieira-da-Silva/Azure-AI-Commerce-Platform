using AICommerce.Application.DTOs.Suppliers;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Services;
using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Moq;
using Xunit;

namespace AICommerce.Tests.Application.Services;

public class SupplierServiceTests
{
    private readonly Mock<ISupplierRepository> _repositoryMock;
    private readonly SupplierService _service;

    public SupplierServiceTests()
    {
        _repositoryMock = new Mock<ISupplierRepository>();
        _service = new SupplierService(_repositoryMock.Object);
    }

    private static Supplier CreateSupplier() =>
        new(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

    [Fact]
    public async Task GetAllAsync_ShouldReturnSuppliers()
    {
        var suppliers = new List<Supplier>
        {
            CreateSupplier(),
            new(
                "Cloud Services LTDA",
                "Cloud Services",
                "98765432000199",
                "contact@cloudservices.com",
                "1155556666")
        };

        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(suppliers);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection()
    {
        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Supplier>());

        Assert.Empty(await _service.GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnSupplier()
    {
        var supplier = CreateSupplier();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        var result = await _service.GetByIdAsync(supplier.Id);

        Assert.NotNull(result);
        Assert.Equal(supplier.Id, result.Id);
        Assert.Equal(supplier.CompanyName, result.CompanyName);
        Assert.Equal(supplier.Email, result.Email);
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
            .ReturnsAsync((Supplier?)null);

        Assert.Null(await _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateSupplier()
    {
        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        _repositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.CompanyName, result.CompanyName);
        Assert.Equal(request.Email, result.Email);
        Assert.True(result.IsActive);

        _repositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task CreateAsync_ShouldThrow_WhenCompanyNameIsInvalid(
        string? companyName)
    {
        var request = new CreateSupplierRequest(
            companyName!,
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("companyName", exception.FieldName);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenDocumentIsEmpty()
    {
        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "",
            "contact@techsolutions.com",
            "1133334444");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("document", exception.FieldName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid-email")]
    public async Task CreateAsync_ShouldThrow_WhenEmailIsInvalid(string? email)
    {
        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            email!,
            "1133334444");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("email", exception.FieldName);
    }

    [Fact]
    public async Task CreateAsync_ShouldAcceptOptionalFieldsAsNull()
    {
        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            null,
            "12345678000199",
            "contact@techsolutions.com",
            null);

        _repositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(request);

        Assert.Equal(string.Empty, result.TradeName);
        Assert.Equal(string.Empty, result.Phone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateSupplier()
    {
        var supplier = CreateSupplier();

        var request = new UpdateSupplierRequest(
            "Tech Solutions Brasil LTDA",
            "Tech Brasil",
            "12345678000199",
            "brasil@techsolutions.com",
            "1155556666");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(supplier.Id, request);

        Assert.True(result);
        Assert.Equal("Tech Solutions Brasil LTDA", supplier.CompanyName);
        Assert.Equal("brasil@techsolutions.com", supplier.Email);
        Assert.NotNull(supplier.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        var request = new UpdateSupplierRequest(
            "Tech Solutions",
            "Tech",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Supplier?)null);

        Assert.False(await _service.UpdateAsync(id, request));
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotPersist_WhenEmailIsInvalid()
    {
        var supplier = CreateSupplier();

        var request = new UpdateSupplierRequest(
            "Tech Brasil",
            "Tech",
            "12345678000199",
            "invalid-email",
            "1155556666");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.UpdateAsync(supplier.Id, request));

        Assert.Equal("email", exception.FieldName);
        Assert.Equal("Tech Solutions LTDA", supplier.CompanyName);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                It.IsAny<Supplier>(),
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
    public async Task ActivateAsync_ShouldActivateSupplier()
    {
        var supplier = CreateSupplier();
        supplier.Deactivate();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Assert.True(await _service.ActivateAsync(supplier.Id));
        Assert.True(supplier.IsActive);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                supplier,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateSupplier()
    {
        var supplier = CreateSupplier();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Supplier>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Assert.True(await _service.DeactivateAsync(supplier.Id));
        Assert.False(supplier.IsActive);
    }

    [Fact]
    public async Task ActivateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Supplier?)null);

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
            .ReturnsAsync((Supplier?)null);

        Assert.False(await _service.DeactivateAsync(id));
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenRepositoryIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new SupplierService(null!));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateAsync(null!));
    }
}