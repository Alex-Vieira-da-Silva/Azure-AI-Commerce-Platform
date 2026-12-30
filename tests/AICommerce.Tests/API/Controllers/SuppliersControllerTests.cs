using AICommerce.API.Controllers;
using AICommerce.Application.DTOs.Suppliers;
using AICommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AICommerce.Tests.API.Controllers;

public class SuppliersControllerTests
{
    private readonly Mock<ISupplierService> _serviceMock;
    private readonly SuppliersController _controller;

    public SuppliersControllerTests()
    {
        _serviceMock = new Mock<ISupplierService>();

        _controller = new SuppliersController(
            _serviceMock.Object);
    }

    private static SupplierResponse CreateSupplierResponse()
    {
        return new SupplierResponse(
            Guid.NewGuid(),
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444",
            true,
            DateTime.UtcNow,
            null);
    }

    // ==========================================
    // GET ALL
    // ==========================================

    [Fact]
    public async Task GetAll_ShouldReturnOk_WhenSuppliersExist()
    {
        // Arrange
        var suppliers = new List<SupplierResponse>
        {
            CreateSupplierResponse(),

            new SupplierResponse(
                Guid.NewGuid(),
                "Cloud Services LTDA",
                "Cloud Services",
                "98765432000199",
                "contact@cloudservices.com",
                "1155556666",
                true,
                DateTime.UtcNow,
                null)
        };

        _serviceMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(suppliers);

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<SupplierResponse>>(
            okResult.Value);

        Assert.Equal(2, response.Count);

        Assert.Contains(
            response,
            x => x.CompanyName == "Tech Solutions LTDA");

        Assert.Contains(
            response,
            x => x.CompanyName == "Cloud Services LTDA");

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
            .ReturnsAsync(new List<SupplierResponse>());

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<SupplierResponse>>(
            okResult.Value);

        Assert.Empty(response);
    }

    // ==========================================
    // GET BY ID
    // ==========================================

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenSupplierExists()
    {
        // Arrange
        var supplier = CreateSupplierResponse();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                supplier.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        // Act
        var result = await _controller.GetById(
            supplier.Id,
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsType<SupplierResponse>(
            okResult.Value);

        Assert.Equal(supplier.Id, response.Id);
        Assert.Equal(supplier.CompanyName, response.CompanyName);
        Assert.Equal(supplier.TradeName, response.TradeName);
        Assert.Equal(supplier.Document, response.Document);
        Assert.Equal(supplier.Email, response.Email);
        Assert.Equal(supplier.Phone, response.Phone);
        Assert.True(response.IsActive);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((SupplierResponse?)null);

        // Act
        var result = await _controller.GetById(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    // ==========================================
    // CREATE
    // ==========================================

    [Fact]
    public async Task Create_ShouldReturnCreatedAtAction_WhenRequestIsValid()
    {
        // Arrange
        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        var supplier = CreateSupplierResponse();

        _serviceMock
            .Setup(x => x.CreateAsync(
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplier);

        // Act
        var result = await _controller.Create(
            request,
            CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(
            result.Result);

        Assert.Equal(
            nameof(SuppliersController.GetById),
            createdResult.ActionName);

        Assert.Equal(
            supplier.Id,
            createdResult.RouteValues!["id"]);

        Assert.Equal(supplier, createdResult.Value);

        _serviceMock.Verify(
            x => x.CreateAsync(
                request,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ==========================================
    // UPDATE
    // ==========================================

    [Fact]
    public async Task Update_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        var request = new UpdateSupplierRequest(
            "Tech Solutions Brasil LTDA",
            "Tech Brasil",
            "12345678000199",
            "brasil@techsolutions.com",
            "1155556666");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                supplierId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(
            supplierId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.UpdateAsync(
                supplierId,
                request,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        var request = new UpdateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                supplierId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(
            supplierId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // DELETE
    // ==========================================

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.DeleteAsync(
                supplierId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // ACTIVATE
    // ==========================================

    [Fact]
    public async Task Activate_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.ActivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Activate(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.ActivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Activate_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.ActivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Activate(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // DEACTIVATE
    // ==========================================

    [Fact]
    public async Task Deactivate_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeactivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Deactivate(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.DeactivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Deactivate_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        var supplierId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeactivateAsync(
                supplierId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Deactivate(
            supplierId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // CONSTRUCTOR
    // ==========================================

    [Fact]
    public void Constructor_ShouldThrow_WhenServiceIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new SuppliersController(null!));
    }
}