using AICommerce.API.Controllers;
using AICommerce.Application.DTOs.Products;
using AICommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AICommerce.Tests.API.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _serviceMock;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _serviceMock = new Mock<IProductService>();

        _controller = new ProductsController(
            _serviceMock.Object);
    }

    private static ProductResponse CreateProductResponse()
    {
        return new ProductResponse(
            Guid.NewGuid(),
            "Notebook Dell",
            "Notebook 16GB RAM",
            4500m,
            "Electronics",
            DateTime.UtcNow,
            null);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk_WhenProductsExist()
    {
        // Arrange
        var products = new List<ProductResponse>
        {
            CreateProductResponse(),
            CreateProductResponse()
        };

        _serviceMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<ProductResponse>>(
            okResult.Value);

        Assert.Equal(2, response.Count);

        _serviceMock.Verify(
            x => x.GetAllAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOk_WhenCollectionIsEmpty()
    {
        // Arrange
        _serviceMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductResponse>());

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<ProductResponse>>(
            okResult.Value);

        Assert.Empty(response);
    }

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenProductExists()
    {
        // Arrange
        var product = CreateProductResponse();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(
            product.Id,
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsType<ProductResponse>(
            okResult.Value);

        Assert.Equal(product.Id, response.Id);
        Assert.Equal(product.Name, response.Name);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductResponse?)null);

        // Act
        var result = await _controller.GetById(
            productId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedAtAction_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateProductRequest(
            "Notebook Dell",
            "Notebook 16GB RAM",
            4500m,
            "Electronics");

        var product = CreateProductResponse();

        _serviceMock
            .Setup(x => x.CreateAsync(
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.Create(
            request,
            CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(
            result.Result);

        Assert.Equal(
            nameof(ProductsController.GetById),
            createdResult.ActionName);

        Assert.Equal(product.Id, createdResult.RouteValues!["id"]);
        Assert.Equal(product, createdResult.Value);

        _serviceMock.Verify(
            x => x.CreateAsync(
                request,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var request = new UpdateProductRequest(
            "Notebook Dell Pro",
            "Notebook 32GB RAM",
            5500m,
            "Computers");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                productId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(
            productId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.UpdateAsync(
                productId,
                request,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var request = new UpdateProductRequest(
            "Notebook Dell",
            "Description",
            4500m,
            "Electronics");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                productId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(
            productId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(
            productId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.DeleteAsync(
                productId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                productId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(
            productId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenServiceIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new ProductsController(null!));
    }
}