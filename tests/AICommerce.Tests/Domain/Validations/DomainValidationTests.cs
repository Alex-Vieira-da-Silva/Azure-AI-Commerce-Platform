using AICommerce.Domain.Exceptions;
using AICommerce.Domain.Validations;
using Xunit;

namespace AICommerce.Tests.Domain.Validations;

public class DomainValidationTests
{
    // ==========================================
    // REQUIRED VALIDATION
    // ==========================================

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Required_ShouldThrowDomainValidationException_WhenValueIsInvalid(
        string? value)
    {
        // Arrange
        const string fieldName = "name";

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.Required(value, fieldName));

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal("name is required.", exception.Message);
    }

    [Theory]
    [InlineData("Alex")]
    [InlineData("Product")]
    [InlineData("Supplier")]
    [InlineData("Customer")]
    public void Required_ShouldNotThrow_WhenValueIsValid(
        string value)
    {
        // Arrange
        const string fieldName = "name";

        // Act
        var exception = Record.Exception(() =>
            DomainValidation.Required(value, fieldName));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void Required_ShouldPreserveFieldName_WhenValidationFails()
    {
        // Arrange
        const string fieldName = "category";

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.Required("", fieldName));

        // Assert
        Assert.Equal("category", exception.FieldName);
        Assert.Equal("category is required.", exception.Message);
    }

    // ==========================================
    // NON-NEGATIVE VALIDATION
    // ==========================================

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(-100)]
    [InlineData(-9999)]
    public void NonNegative_ShouldThrowDomainValidationException_WhenValueIsNegative(
        int value)
    {
        // Arrange
        const string fieldName = "price";

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.NonNegative(value, fieldName));

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal(
            "price cannot be negative.",
            exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(1500)]
    public void NonNegative_ShouldNotThrow_WhenValueIsValid(
        int value)
    {
        // Arrange
        const string fieldName = "price";

        // Act
        var exception = Record.Exception(() =>
            DomainValidation.NonNegative(value, fieldName));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void NonNegative_ShouldAcceptZero()
    {
        // Act
        var exception = Record.Exception(() =>
            DomainValidation.NonNegative(0m, "price"));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void NonNegative_ShouldAcceptDecimalValues()
    {
        // Arrange
        const decimal price = 1499.99m;

        // Act
        var exception = Record.Exception(() =>
            DomainValidation.NonNegative(price, "price"));

        // Assert
        Assert.Null(exception);
    }

    // ==========================================
    // EMAIL VALIDATION
    // ==========================================

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("invalid-email")]
    [InlineData("alex.example.com")]
    public void ValidEmail_ShouldThrowDomainValidationException_WhenEmailIsInvalid(
        string? email)
    {
        // Arrange
        const string fieldName = "email";

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.ValidEmail(email, fieldName));

        // Assert
        Assert.Equal(fieldName, exception.FieldName);

        Assert.Contains(
            exception.Message,
            new[]
            {
                "email is required.",
                "email is invalid."
            });
    }

    [Theory]
    [InlineData("alex@example.com")]
    [InlineData("contact@company.com")]
    [InlineData("supplier@business.com.br")]
    public void ValidEmail_ShouldNotThrow_WhenEmailIsValid(
        string email)
    {
        // Arrange
        const string fieldName = "email";

        // Act
        var exception = Record.Exception(() =>
            DomainValidation.ValidEmail(email, fieldName));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void ValidEmail_ShouldPreserveFieldName_WhenEmailIsInvalid()
    {
        // Arrange
        const string fieldName = "customerEmail";

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.ValidEmail(
                "invalid-email",
                fieldName));

        // Assert
        Assert.Equal(fieldName, exception.FieldName);
        Assert.Equal(
            "customerEmail is invalid.",
            exception.Message);
    }

    // ==========================================
    // EXCEPTION TYPE VALIDATION
    // ==========================================

    [Fact]
    public void Required_ShouldThrowSpecificDomainException()
    {
        // Act
        Exception exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.Required("", "name"));

        // Assert
        Assert.IsType<DomainValidationException>(exception);
    }

    [Fact]
    public void NonNegative_ShouldThrowSpecificDomainException()
    {
        // Act
        Exception exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.NonNegative(-100m, "price"));

        // Assert
        Assert.IsType<DomainValidationException>(exception);
    }

    [Fact]
    public void ValidEmail_ShouldThrowSpecificDomainException()
    {
        // Act
        Exception exception = Assert.Throws<DomainValidationException>(() =>
            DomainValidation.ValidEmail(
                "invalid-email",
                "email"));

        // Assert
        Assert.IsType<DomainValidationException>(exception);
    }
}