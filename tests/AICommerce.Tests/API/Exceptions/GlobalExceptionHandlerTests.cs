using System.Text.Json;
using AICommerce.API.Exceptions;
using AICommerce.Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AICommerce.Tests.API.Exceptions;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<ILogger<GlobalExceptionHandler>> _loggerMock;
    private readonly GlobalExceptionHandler _handler;

    public GlobalExceptionHandlerTests()
    {
        _loggerMock = new Mock<ILogger<GlobalExceptionHandler>>();

        _handler = new GlobalExceptionHandler(
            _loggerMock.Object);
    }

    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();

        context.Request.Path = "/api/products";

        context.Response.Body = new MemoryStream();

        return context;
    }

    private static async Task<JsonDocument> ReadResponseAsync(
        HttpContext context)
    {
        context.Response.Body.Position = 0;

        return await JsonDocument.ParseAsync(
            context.Response.Body);
    }

    // ==========================================
    // DOMAIN VALIDATION EXCEPTION
    // ==========================================

    [Fact]
    public async Task TryHandleAsync_ShouldReturnBadRequest_WhenDomainValidationExceptionOccurs()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new DomainValidationException(
            "price",
            "price cannot be negative.");

        // Act
        var handled = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(handled);

        Assert.Equal(
            StatusCodes.Status400BadRequest,
            context.Response.StatusCode);

        using var response = await ReadResponseAsync(context);

        var root = response.RootElement;

        Assert.Equal(
            "Domain validation error",
            root.GetProperty("title").GetString());

        Assert.Equal(
            "price cannot be negative.",
            root.GetProperty("detail").GetString());

        Assert.Equal(
            "price",
            root.GetProperty("field").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturnFieldName_WhenValidationFails()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new DomainValidationException(
            "email",
            "email is invalid.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            "email",
            response.RootElement
                .GetProperty("field")
                .GetString());
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturnTraceId_WhenExceptionOccurs()
    {
        // Arrange
        var context = CreateHttpContext();

        context.TraceIdentifier = "test-trace-123";

        var exception = new DomainValidationException(
            "name",
            "name is required.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            "test-trace-123",
            response.RootElement
                .GetProperty("traceId")
                .GetString());
    }

    // ==========================================
    // KEY NOT FOUND EXCEPTION
    // ==========================================

    [Fact]
    public async Task TryHandleAsync_ShouldReturnNotFound_WhenKeyNotFoundExceptionOccurs()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new KeyNotFoundException(
            "Product not found.");

        // Act
        var handled = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(handled);

        Assert.Equal(
            StatusCodes.Status404NotFound,
            context.Response.StatusCode);

        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            "Resource not found",
            response.RootElement
                .GetProperty("title")
                .GetString());

        Assert.False(
            response.RootElement.TryGetProperty(
                "field",
                out _));
    }

    // ==========================================
    // INTERNAL SERVER ERROR
    // ==========================================

    [Fact]
    public async Task TryHandleAsync_ShouldReturnInternalServerError_WhenUnexpectedExceptionOccurs()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new InvalidOperationException(
            "Database connection failed.");

        // Act
        var handled = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(handled);

        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);

        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            "Internal server error",
            response.RootElement
                .GetProperty("title")
                .GetString());

        Assert.Equal(
            "An unexpected error occurred.",
            response.RootElement
                .GetProperty("detail")
                .GetString());
    }

    [Fact]
    public async Task TryHandleAsync_ShouldNotExposeInternalExceptionMessage()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new Exception(
            "Sensitive database connection string.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        var responseText = response.RootElement.ToString();

        Assert.DoesNotContain(
            "Sensitive database connection string.",
            responseText);
    }

    // ==========================================
    // PROBLEM DETAILS
    // ==========================================

    [Fact]
    public async Task TryHandleAsync_ShouldReturnProblemDetailsWithRequestPath()
    {
        // Arrange
        var context = CreateHttpContext();

        context.Request.Path = "/api/customers";

        var exception = new DomainValidationException(
            "email",
            "email is required.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            "/api/customers",
            response.RootElement
                .GetProperty("instance")
                .GetString());
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturnJsonContentType()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new DomainValidationException(
            "name",
            "name is required.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.NotNull(context.Response.ContentType);

        Assert.Contains(
            "application/json",
            context.Response.ContentType);
    }

    [Fact]
    public async Task TryHandleAsync_ShouldReturnCorrectStatusInsideProblemDetails()
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new DomainValidationException(
            "category",
            "category is required.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            400,
            response.RootElement
                .GetProperty("status")
                .GetInt32());
    }

    // ==========================================
    // MULTIPLE VALIDATION FIELDS
    // ==========================================

    [Theory]
    [InlineData("name", "name is required.")]
    [InlineData("email", "email is invalid.")]
    [InlineData("price", "price cannot be negative.")]
    [InlineData("category", "category is required.")]
    [InlineData("document", "document is required.")]
    public async Task TryHandleAsync_ShouldReturnCorrectFieldAndMessage(
        string fieldName,
        string message)
    {
        // Arrange
        var context = CreateHttpContext();

        var exception = new DomainValidationException(
            fieldName,
            message);

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        using var response = await ReadResponseAsync(context);

        Assert.Equal(
            fieldName,
            response.RootElement
                .GetProperty("field")
                .GetString());

        Assert.Equal(
            message,
            response.RootElement
                .GetProperty("detail")
                .GetString());
    }
}