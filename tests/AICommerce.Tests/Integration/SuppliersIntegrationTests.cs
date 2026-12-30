using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AICommerce.Application.DTOs.Suppliers;
using Xunit;

namespace AICommerce.Tests.Integration;

public class SuppliersIntegrationTests
{
    private static CreateSupplierRequest CreateValidRequest()
    {
        return new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");
    }

    private static async Task<SupplierResponse> CreateSupplierAsync(
        HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/suppliers",
            CreateValidRequest());

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var supplier = await response.Content
            .ReadFromJsonAsync<SupplierResponse>();

        Assert.NotNull(supplier);

        return supplier;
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
        var response = await client.GetAsync("/api/suppliers");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var suppliers = await response.Content
            .ReadFromJsonAsync<List<SupplierResponse>>();

        Assert.NotNull(suppliers);
        Assert.Empty(suppliers);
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
            "/api/suppliers",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var supplier = await response.Content
            .ReadFromJsonAsync<SupplierResponse>();

        Assert.NotNull(supplier);
        Assert.NotEqual(Guid.Empty, supplier.Id);
        Assert.Equal(request.CompanyName, supplier.CompanyName);
        Assert.Equal(request.TradeName, supplier.TradeName);
        Assert.Equal(request.Document, supplier.Document);
        Assert.Equal(request.Email, supplier.Email);
        Assert.Equal(request.Phone, supplier.Phone);
        Assert.True(supplier.IsActive);
        Assert.Null(supplier.UpdatedAt);

        Assert.NotNull(response.Headers.Location);
    }

    // ==========================================
    // GET BY ID
    // ==========================================

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenSupplierExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var createdSupplier = await CreateSupplierAsync(client);

        // Act
        var response = await client.GetAsync(
            $"/api/suppliers/{createdSupplier.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var supplier = await response.Content
            .ReadFromJsonAsync<SupplierResponse>();

        Assert.NotNull(supplier);
        Assert.Equal(createdSupplier.Id, supplier.Id);
        Assert.Equal(createdSupplier.CompanyName, supplier.CompanyName);
        Assert.Equal(createdSupplier.Email, supplier.Email);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenSupplierDoesNotExist()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var supplierId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync(
            $"/api/suppliers/{supplierId}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    // ==========================================
    // UPDATE
    // ==========================================

    [Fact]
    public async Task Update_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var supplier = await CreateSupplierAsync(client);

        var updateRequest = new UpdateSupplierRequest(
            "Tech Solutions Brasil LTDA",
            "Tech Brasil",
            "12345678000199",
            "brasil@techsolutions.com",
            "1155556666");

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/suppliers/{supplier.Id}",
            updateRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedSupplier = await client
            .GetFromJsonAsync<SupplierResponse>(
                $"/api/suppliers/{supplier.Id}");

        Assert.NotNull(updatedSupplier);
        Assert.Equal(
            "Tech Solutions Brasil LTDA",
            updatedSupplier.CompanyName);

        Assert.Equal("Tech Brasil", updatedSupplier.TradeName);
        Assert.Equal("brasil@techsolutions.com", updatedSupplier.Email);
        Assert.Equal("1155556666", updatedSupplier.Phone);
        Assert.NotNull(updatedSupplier.UpdatedAt);
    }

    // ==========================================
    // DELETE
    // ==========================================

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var supplier = await CreateSupplierAsync(client);

        // Act
        var response = await client.DeleteAsync(
            $"/api/suppliers/{supplier.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/suppliers/{supplier.Id}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode);
    }

    // ==========================================
    // DEACTIVATE
    // ==========================================

    [Fact]
    public async Task Deactivate_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var supplier = await CreateSupplierAsync(client);

        // Act
        var response = await client.PatchAsync(
            $"/api/suppliers/{supplier.Id}/deactivate",
            null);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedSupplier = await client
            .GetFromJsonAsync<SupplierResponse>(
                $"/api/suppliers/{supplier.Id}");

        Assert.NotNull(updatedSupplier);
        Assert.False(updatedSupplier.IsActive);
        Assert.NotNull(updatedSupplier.UpdatedAt);
    }

    // ==========================================
    // ACTIVATE
    // ==========================================

    [Fact]
    public async Task Activate_ShouldReturnNoContent_WhenSupplierExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var supplier = await CreateSupplierAsync(client);

        var deactivateResponse = await client.PatchAsync(
            $"/api/suppliers/{supplier.Id}/deactivate",
            null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            deactivateResponse.StatusCode);

        // Act
        var response = await client.PatchAsync(
            $"/api/suppliers/{supplier.Id}/activate",
            null);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedSupplier = await client
            .GetFromJsonAsync<SupplierResponse>(
                $"/api/suppliers/{supplier.Id}");

        Assert.NotNull(updatedSupplier);
        Assert.True(updatedSupplier.IsActive);
    }

    // ==========================================
    // DOMAIN VALIDATION
    // ==========================================

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenEmailIsInvalid()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateSupplierRequest(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "invalid-email",
            "1133334444");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/suppliers",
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
            "email",
            root.GetProperty("field").GetString());

        Assert.Equal(
            400,
            root.GetProperty("status").GetInt32());

        Assert.True(
            root.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenCompanyNameIsEmpty()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateSupplierRequest(
            "",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/suppliers",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}