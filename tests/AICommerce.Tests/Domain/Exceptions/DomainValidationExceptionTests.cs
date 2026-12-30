using AICommerce.Domain.Exceptions;
using Xunit;

namespace AICommerce.Tests.Domain.Exceptions;

public class DomainValidationExceptionTests
{
    // ==========================================
    // VALID CONSTRUCTORS
    // ==========================================

    [Fact]
    public void Constructor_ShouldSetFieldNameAndMessage_WhenParametersAreValid()
    {
        // Arrange
        const string fieldName = "name";
        const string message = "name is required.";

        // Act
        var exception = new DomainValidationException(
            fieldName,
            message);

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal(message, exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public void Constructor_ShouldSetInnerException_WhenProvided()
    {
        // Arrange
        const string fieldName = "email";
        const string message = "email is invalid.";

        var innerException = new FormatException(
            "Invalid email format.");

        // Act
        var exception = new DomainValidationException(
            fieldName,
            message,
            innerException);

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal(message, exception.Message);
        Assert.Same(innerException, exception.InnerException);
    }

    [Theory]
    [InlineData("name", "name is required.")]
    [InlineData("email", "email is invalid.")]
    [InlineData("price", "price cannot be negative.")]
    [InlineData("category", "category is required.")]
    [InlineData("document", "document is required.")]
    public void Constructor_ShouldPreserveFieldNameAndMessage(
        string fieldName,
        string message)
    {
        // Act
        var exception = new DomainValidationException(
            fieldName,
            message);

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal(message, exception.Message);
    }

    // ==========================================
    // FIELD NAME VALIDATION
    // ==========================================

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrow_WhenFieldNameIsInvalid(
        string? fieldName)
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DomainValidationException(
                fieldName!,
                "Validation error."));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void ConstructorWithInnerException_ShouldThrow_WhenFieldNameIsInvalid(
        string? fieldName)
    {
        // Arrange
        var innerException = new FormatException(
            "Original error.");

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DomainValidationException(
                fieldName!,
                "Validation error.",
                innerException));
    }

    // ==========================================
    // MESSAGE VALIDATION
    // ==========================================

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_ShouldThrow_WhenMessageIsInvalid(
        string? message)
    {
        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DomainValidationException(
                "name",
                message!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void ConstructorWithInnerException_ShouldThrow_WhenMessageIsInvalid(
        string? message)
    {
        // Arrange
        var innerException = new FormatException(
            "Original error.");

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DomainValidationException(
                "name",
                message!,
                innerException));
    }

    // ==========================================
    // INNER EXCEPTION VALIDATION
    // ==========================================

    [Fact]
    public void Constructor_ShouldThrow_WhenInnerExceptionIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new DomainValidationException(
                "email",
                "email is invalid.",
                null!));
    }

    [Fact]
    public void Constructor_ShouldPreserveOriginalInnerException()
    {
        // Arrange
        var originalException = new InvalidOperationException(
            "Original error.");

        // Act
        var exception = new DomainValidationException(
            "document",
            "Document validation failed.",
            originalException);

        // Assert
        Assert.NotNull(exception.InnerException);
        Assert.Same(originalException, exception.InnerException);
        Assert.Equal(
            "Original error.",
            exception.InnerException.Message);
    }

    // ==========================================
    // EXCEPTION TYPE
    // ==========================================

    [Fact]
    public void Constructor_ShouldPreserveExceptionType()
    {
        // Act
        Exception exception = new DomainValidationException(
            "price",
            "price cannot be negative.");

        // Assert
        Assert.IsType<DomainValidationException>(exception);
    }
}