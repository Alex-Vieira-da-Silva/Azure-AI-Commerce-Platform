using AICommerce.API.Controllers;
using AICommerce.Application.DTOs.Customers;
using AICommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AICommerce.Tests.API.Controllers;

public class CustomersControllerTests
{
    private readonly Mock<ICustomerService> _serviceMock;
    private readonly CustomersController _controller;

    public CustomersControllerTests()
    {
        _serviceMock = new Mock<ICustomerService>();

        _controller = new CustomersController(
            _serviceMock.Object);
    }

    private static CustomerResponse CreateCustomerResponse()
    {
        return new CustomerResponse(
            Guid.NewGuid(),
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999",
            true,
            DateTime.UtcNow,
            null);
    }

    // ==========================================
    // GET ALL
    // ==========================================

    [Fact]
    public async Task GetAll_ShouldReturnOk_WhenCustomersExist()
    {
        // Arrange
        var customers = new List<CustomerResponse>
        {
            CreateCustomerResponse(),

            new CustomerResponse(
                Guid.NewGuid(),
                "Maria Silva",
                "maria@example.com",
                "98765432100",
                "11888888888",
                true,
                DateTime.UtcNow,
                null)
        };

        _serviceMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customers);

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<CustomerResponse>>(
            okResult.Value);

        Assert.Equal(2, response.Count);

        Assert.Contains(
            response,
            x => x.Name == "Alex Vieira");

        Assert.Contains(
            response,
            x => x.Name == "Maria Silva");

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
            .ReturnsAsync(new List<CustomerResponse>());

        // Act
        var result = await _controller.GetAll(
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsAssignableFrom<
            IReadOnlyCollection<CustomerResponse>>(
            okResult.Value);

        Assert.Empty(response);
    }

    // ==========================================
    // GET BY ID
    // ==========================================

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenCustomerExists()
    {
        // Arrange
        var customer = CreateCustomerResponse();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        // Act
        var result = await _controller.GetById(
            customer.Id,
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result);

        var response = Assert.IsType<CustomerResponse>(
            okResult.Value);

        Assert.Equal(customer.Id, response.Id);
        Assert.Equal(customer.Name, response.Name);
        Assert.Equal(customer.Email, response.Email);
        Assert.Equal(customer.Document, response.Document);
        Assert.Equal(customer.Phone, response.Phone);
        Assert.True(response.IsActive);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.GetByIdAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerResponse?)null);

        // Act
        var result = await _controller.GetById(
            customerId,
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
        var request = new CreateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");

        var customer = CreateCustomerResponse();

        _serviceMock
            .Setup(x => x.CreateAsync(
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        // Act
        var result = await _controller.Create(
            request,
            CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(
            result.Result);

        Assert.Equal(
            nameof(CustomersController.GetById),
            createdResult.ActionName);

        Assert.Equal(
            customer.Id,
            createdResult.RouteValues!["id"]);

        Assert.Equal(customer, createdResult.Value);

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
    public async Task Update_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        var request = new UpdateCustomerRequest(
            "Alex Vieira Atualizado",
            "alex.updated@example.com",
            "12345678900",
            "11888888888");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                customerId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(
            customerId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.UpdateAsync(
                customerId,
                request,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        var request = new UpdateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");

        _serviceMock
            .Setup(x => x.UpdateAsync(
                customerId,
                request,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(
            customerId,
            request,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // DELETE
    // ==========================================

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(
            customerId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.DeleteAsync(
                customerId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeleteAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(
            customerId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // ACTIVATE
    // ==========================================

    [Fact]
    public async Task Activate_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.ActivateAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Activate(
            customerId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.ActivateAsync(
                customerId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Activate_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.ActivateAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Activate(
            customerId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    // ==========================================
    // DEACTIVATE
    // ==========================================

    [Fact]
    public async Task Deactivate_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeactivateAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Deactivate(
            customerId,
            CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _serviceMock.Verify(
            x => x.DeactivateAsync(
                customerId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Deactivate_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _serviceMock
            .Setup(x => x.DeactivateAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Deactivate(
            customerId,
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
            new CustomersController(null!));
    }
}