using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AICommerce.Application.DTOs.Customers;
using Xunit;

namespace AICommerce.Tests.Integration;

public class CustomersIntegrationTests
{
    private static CreateCustomerRequest CreateValidRequest()
    {
        return new CreateCustomerRequest(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");
    }

    private static async Task<CustomerResponse> CreateCustomerAsync(
        HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/customers",
            CreateValidRequest());

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var customer = await response.Content
            .ReadFromJsonAsync<CustomerResponse>();

        Assert.NotNull(customer);

        return customer;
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
        var response = await client.GetAsync("/api/customers");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var customers = await response.Content
            .ReadFromJsonAsync<List<CustomerResponse>>();

        Assert.NotNull(customers);
        Assert.Empty(customers);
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
            "/api/customers",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var customer = await response.Content
            .ReadFromJsonAsync<CustomerResponse>();

        Assert.NotNull(customer);
        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(request.Name, customer.Name);
        Assert.Equal(request.Email, customer.Email);
        Assert.Equal(request.Document, customer.Document);
        Assert.Equal(request.Phone, customer.Phone);
        Assert.True(customer.IsActive);
        Assert.Null(customer.UpdatedAt);

        Assert.NotNull(response.Headers.Location);
    }

    // ==========================================
    // GET BY ID
    // ==========================================

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenCustomerExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var createdCustomer = await CreateCustomerAsync(client);

        // Act
        var response = await client.GetAsync(
            $"/api/customers/{createdCustomer.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var customer = await response.Content
            .ReadFromJsonAsync<CustomerResponse>();

        Assert.NotNull(customer);
        Assert.Equal(createdCustomer.Id, customer.Id);
        Assert.Equal(createdCustomer.Name, customer.Name);
        Assert.Equal(createdCustomer.Email, customer.Email);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var customerId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync(
            $"/api/customers/{customerId}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    // ==========================================
    // UPDATE
    // ==========================================

    [Fact]
    public async Task Update_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var customer = await CreateCustomerAsync(client);

        var updateRequest = new UpdateCustomerRequest(
            "Alex Vieira Atualizado",
            "alex.updated@example.com",
            "12345678900",
            "11888888888");

        // Act
        var response = await client.PutAsJsonAsync(
            $"/api/customers/{customer.Id}",
            updateRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedCustomer = await client
            .GetFromJsonAsync<CustomerResponse>(
                $"/api/customers/{customer.Id}");

        Assert.NotNull(updatedCustomer);
        Assert.Equal("Alex Vieira Atualizado", updatedCustomer.Name);
        Assert.Equal("alex.updated@example.com", updatedCustomer.Email);
        Assert.Equal("11888888888", updatedCustomer.Phone);
        Assert.NotNull(updatedCustomer.UpdatedAt);
    }

    // ==========================================
    // DELETE
    // ==========================================

    [Fact]
    public async Task Delete_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var customer = await CreateCustomerAsync(client);

        // Act
        var response = await client.DeleteAsync(
            $"/api/customers/{customer.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var getResponse = await client.GetAsync(
            $"/api/customers/{customer.Id}");

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode);
    }

    // ==========================================
    // DEACTIVATE
    // ==========================================

    [Fact]
    public async Task Deactivate_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var customer = await CreateCustomerAsync(client);

        // Act
        var response = await client.PatchAsync(
            $"/api/customers/{customer.Id}/deactivate",
            null);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedCustomer = await client
            .GetFromJsonAsync<CustomerResponse>(
                $"/api/customers/{customer.Id}");

        Assert.NotNull(updatedCustomer);
        Assert.False(updatedCustomer.IsActive);
        Assert.NotNull(updatedCustomer.UpdatedAt);
    }

    // ==========================================
    // ACTIVATE
    // ==========================================

    [Fact]
    public async Task Activate_ShouldReturnNoContent_WhenCustomerExists()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var customer = await CreateCustomerAsync(client);

        await client.PatchAsync(
            $"/api/customers/{customer.Id}/deactivate",
            null);

        // Act
        var response = await client.PatchAsync(
            $"/api/customers/{customer.Id}/activate",
            null);

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var updatedCustomer = await client
            .GetFromJsonAsync<CustomerResponse>(
                $"/api/customers/{customer.Id}");

        Assert.NotNull(updatedCustomer);
        Assert.True(updatedCustomer.IsActive);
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

        var request = new CreateCustomerRequest(
            "Alex Vieira",
            "invalid-email",
            "12345678900",
            "11999999999");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers",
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
    public async Task Create_ShouldReturnBadRequest_WhenNameIsEmpty()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var request = new CreateCustomerRequest(
            "",
            "alex@example.com",
            "12345678900",
            "11999999999");

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/customers",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}