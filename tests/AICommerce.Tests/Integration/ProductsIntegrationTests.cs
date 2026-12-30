using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AICommerce.Application.DTOs.Products;
using Xunit;

namespace AICommerce.Tests.Integration;

public class ProductsIntegrationTests
{
    private static CreateProductRequest CreateValidRequest()
    {
        return new CreateProductRequest(
            "Notebook Dell",
            "Notebook com 16GB RAM",
            4500m,
            "Electronics");
    }

    // ==========================================
    // GET ALL
    // ==========================================

    [Fact]
    public async Task GetAll_ShouldReturnOk_WhenRepositoryIsEmpty()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/products");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content
            .ReadFromJsonAsync<List<ProductResponse>>();

        Assert.NotNull(products);
        Assert.Empty(products);
    }

    // ==========================================
    // CREATE
    // ==========================================

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenRequestIsValid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = CreateValidRequest();

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(request.Name, product.Name);
        Assert.Equal(request.Description, product.Description);
        Assert.Equal(request.Price, product.Price);
        Assert.Equal(request.Category, product.Category);

        Assert.NotNull(response.Headers.Location);
    }

    // ==========================================
    // GET BY ID
    // ==========================================

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenProductExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/products",
            CreateValidRequest());

        createResponse.EnsureSuccessStatusCode();

        var createdProduct = await createResponse.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(createdProduct);

        // Act
        var response = await client.GetAsync(
            $"/api/products/{createdProduct.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.Equal(createdProduct.Id, product.Id);
        Assert.Equal(createdProduct.Name, product.Name);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var productId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync(
            $"/api/products/{productId}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    // ==========================================
    // UPDATE
    // ==========================================

    [Fact]
    public async Task Update_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/products",
            CreateValidRequest());

        createResponse.EnsureSuccessStatusCode();

        var product = await createResponse.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);

        var updateRequest = new UpdateProductRequest(
            "Notebook Dell Pro",
            "Notebook com 32GB RAM",
            5500m,
            "Computers");

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/products/{product.Id}",
            updateRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedProduct = await client
            .GetFromJsonAsync<ProductResponse>(
                $"/api/products/{product.Id}");

        Assert.NotNull(updatedProduct);
        Assert.Equal("Notebook Dell Pro", updatedProduct.Name);
        Assert.Equal(5500m, updatedProduct.Price);
        Assert.NotNull(updatedProduct.UpdatedAt);
    }

    // ==========================================
    // DELETE
    // ==========================================

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenProductExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/api/products",
            CreateValidRequest());

        createResponse.EnsureSuccessStatusCode();

        var product = await createResponse.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);

        // Act
        var response = await client.DeleteAsync(
            $"/api/products/{product.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/products/{product.Id}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode);
    }

    // ==========================================
    // DOMAIN VALIDATION
    // ==========================================

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenPriceIsNegative()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateProductRequest(
            "Notebook Dell",
            "Notebook com 16GB RAM",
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

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var root = json.RootElement;

        Assert.Equal(
            "Domain validation error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "price",
            root.GetProperty("field").GetString());

        Assert.Equal(
            400,
            root.GetProperty("status").GetInt32());

        Assert.True(
            root.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenNameIsEmpty()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateProductRequest(
            "",
            "Description",
            100m,
            "Electronics");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}