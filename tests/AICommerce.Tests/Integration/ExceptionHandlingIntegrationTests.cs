using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AICommerce.Application.DTOs.Products;
using AICommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Xunit;

namespace AICommerce.Tests.Integration;

public class ExceptionHandlingIntegrationTests
{
    // ==========================================
    // HELPER - READ JSON RESPONSE
    // ==========================================

    private static async Task<JsonDocument> ReadJsonAsync(
        HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        return JsonDocument.Parse(content);
    }

    // ==========================================
    // HELPER - CREATE FACTORY WITH MOCK
    // ==========================================

    private static Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>
        CreateFactoryWithMock(
            Mock<IProductService> serviceMock)
    {
        var factory = new CustomWebApplicationFactory();

        return factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IProductService>();

                services.AddScoped<IProductService>(
                    _ => serviceMock.Object);
            });
        });
    }

    // ==========================================
    // 400 - DOMAIN VALIDATION EXCEPTION
    // ==========================================

    [Fact]
    public async Task CreateProduct_ShouldReturnBadRequest_WhenPriceIsNegative()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateProductRequest(
            "Notebook Dell",
            "Notebook 16GB RAM",
            -100m,
            "Electronics");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var json = await ReadJsonAsync(response);

        var root = json.RootElement;

        Assert.Equal(
            400,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "Domain validation error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "price cannot be negative.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            "price",
            root.GetProperty("field").GetString());

        Assert.Equal(
            "/api/products",
            root.GetProperty("instance").GetString());

        Assert.False(
            string.IsNullOrWhiteSpace(
                root.GetProperty("traceId").GetString()));
    }

    // ==========================================
    // 404 - KEY NOT FOUND EXCEPTION
    // ==========================================

    [Fact]
    public async Task GetProduct_ShouldReturnNotFound_WhenServiceThrowsKeyNotFoundException()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var serviceMock = new Mock<IProductService>();

        serviceMock
            .Setup(x => x.GetByIdAsync(
                productId,
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new KeyNotFoundException("Product not found."));

        using var factory = CreateFactoryWithMock(serviceMock);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            $"/api/products/{productId}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        using var json = await ReadJsonAsync(response);

        var root = json.RootElement;

        Assert.Equal(
            404,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "Resource not found",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "The requested resource was not found.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            $"/api/products/{productId}",
            root.GetProperty("instance").GetString());

        Assert.True(
            root.TryGetProperty("traceId", out _));

        Assert.False(
            root.TryGetProperty("field", out _));

        serviceMock.Verify(
            x => x.GetByIdAsync(
                productId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ==========================================
    // 500 - INTERNAL SERVER ERROR
    // ==========================================

    [Fact]
    public async Task GetProducts_ShouldReturnInternalServerError_WhenUnexpectedExceptionOccurs()
    {
        // Arrange
        var serviceMock = new Mock<IProductService>();

        serviceMock
            .Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(
                new InvalidOperationException(
                    "Sensitive database connection string."));

        using var factory = CreateFactoryWithMock(serviceMock);
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/products");

        // Assert
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        using var json = await ReadJsonAsync(response);

        var root = json.RootElement;

        Assert.Equal(
            500,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "Internal server error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "An unexpected error occurred.",
            root.GetProperty("detail").GetString());

        Assert.True(
            root.TryGetProperty("traceId", out _));

        Assert.False(
            root.TryGetProperty("field", out _));

        // Verifica se a mensagem interna não foi exposta.
        var responseContent =
            await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(
            "Sensitive database connection string.",
            responseContent);

        serviceMock.Verify(
            x => x.GetAllAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ==========================================
    // 400 - INVALID CATEGORY
    // ==========================================

    [Fact]
    public async Task CreateProduct_ShouldReturnBadRequest_WhenCategoryIsInvalid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateProductRequest(
            "Notebook Dell",
            "Notebook 16GB RAM",
            4500m,
            "");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        using var json = await ReadJsonAsync(response);

        var root = json.RootElement;

        Assert.Equal(
            400,
            root.GetProperty("status").GetInt32());

        Assert.True(
            root.TryGetProperty("traceId", out _));
    }
}