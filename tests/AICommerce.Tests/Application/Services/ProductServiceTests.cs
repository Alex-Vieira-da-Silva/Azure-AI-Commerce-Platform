using AICommerce.Application.DTOs.Products;
using AICommerce.Application.Interfaces.Repositories;
using AICommerce.Application.Services;
using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Moq;
using Xunit;

namespace AICommerce.Tests.Application.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _service = new ProductService(_repositoryMock.Object);
    }

    private static Product CreateProduct() =>
        new("Notebook Dell", "16GB RAM", 4500m, "Electronics");

    [Fact]
    public async Task GetAllAsync_ShouldReturnProducts()
    {
        var products = new List<Product>
        {
            CreateProduct(),
            new("Mouse", "Wireless", 150m, "Accessories")
        };

        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);

        _repositoryMock.Verify(
            x => x.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection()
    {
        _repositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenExists()
    {
        var product = CreateProduct();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Price, result.Price);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var id = Guid.NewGuid();

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        Assert.Null(await _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct()
    {
        var request = new CreateProductRequest(
            "Notebook Dell",
            "16GB RAM",
            4500m,
            "Electronics");

        _repositoryMock
            .Setup(x => x.AddAsync(
                It.IsAny<Product>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Price, result.Price);

        _repositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<Product>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenNameIsInvalid()
    {
        var request = new CreateProductRequest(
            "",
            "Description",
            100m,
            "Electronics");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("name", exception.FieldName);

        _repositoryMock.Verify(
            x => x.AddAsync(
                It.IsAny<Product>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenPriceIsNegative()
    {
        var request = new CreateProductRequest(
            "Notebook",
            "Description",
            -100m,
            "Electronics");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("price", exception.FieldName);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenCategoryIsInvalid()
    {
        var request = new CreateProductRequest(
            "Notebook",
            "Description",
            100m,
            "");

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.CreateAsync(request));

        Assert.Equal("category", exception.FieldName);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct()
    {
        var product = CreateProduct();

        var request = new UpdateProductRequest(
            "Notebook Pro",
            "32GB RAM",
            5500m,
            "Computers");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _repositoryMock
            .Setup(x => x.UpdateAsync(
                It.IsAny<Product>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(product.Id, request);

        Assert.True(result);
        Assert.Equal("Notebook Pro", product.Name);
        Assert.Equal(5500m, product.Price);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                product,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenNotFound()
    {
        var id = Guid.NewGuid();

        var request = new UpdateProductRequest(
            "Notebook",
            "Description",
            100m,
            "Electronics");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        Assert.False(await _service.UpdateAsync(id, request));
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotPersist_WhenPriceIsNegative()
    {
        var product = CreateProduct();

        var request = new UpdateProductRequest(
            "Notebook Pro",
            "Description",
            -500m,
            "Computers");

        _repositoryMock
            .Setup(x => x.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(
            () => _service.UpdateAsync(product.Id, request));

        Assert.Equal("price", exception.FieldName);
        Assert.Equal("Notebook Dell", product.Name);

        _repositoryMock.Verify(
            x => x.UpdateAsync(
                It.IsAny<Product>(),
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

        var result = await _service.DeleteAsync(id);

        Assert.Equal(deleted, result);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenRepositoryIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ProductService(null!));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateAsync(null!));
    }
}