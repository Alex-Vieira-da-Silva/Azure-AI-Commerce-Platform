using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Xunit;

namespace AICommerce.Tests.Domain.Entities;

public class ProductTests
{
    private static Product CreateProduct()
    {
        return new Product(
            "Notebook Dell",
            "Notebook 16GB RAM",
            4500m,
            "Electronics");
    }

    [Fact]
    public void Constructor_ShouldCreateProduct_WhenDataIsValid()
    {
        // Arrange & Act
        var product = CreateProduct();

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Notebook Dell", product.Name);
        Assert.Equal("Notebook 16GB RAM", product.Description);
        Assert.Equal(4500m, product.Price);
        Assert.Equal("Electronics", product.Category);
        Assert.NotEqual(default, product.CreatedAt);
        Assert.Null(product.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrow_WhenNameIsInvalid(string? name)
    {
        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Product(name!, "Description", 100m, "Electronics"));

        // Assert
        Assert.Equal("name", exception.FieldName);
        Assert.Equal("name is required.", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenPriceIsNegative()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Product("Notebook", "Description", -100m, "Electronics"));

        Assert.Equal("price", exception.FieldName);
        Assert.Equal("price cannot be negative.", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrow_WhenCategoryIsInvalid(string? category)
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Product("Notebook", "Description", 100m, category!));

        Assert.Equal("category", exception.FieldName);
        Assert.Equal("category is required.", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldAcceptZeroPrice()
    {
        var product = new Product(
            "Free Product",
            "Promotional product",
            0m,
            "Promotions");

        Assert.Equal(0m, product.Price);
    }

    [Fact]
    public void Constructor_ShouldTrimValues()
    {
        var product = new Product(
            "  Notebook Dell  ",
            "  Description  ",
            4500m,
            "  Electronics  ");

        Assert.Equal("Notebook Dell", product.Name);
        Assert.Equal("Description", product.Description);
        Assert.Equal("Electronics", product.Category);
    }

    [Fact]
    public void Update_ShouldUpdateProduct_WhenDataIsValid()
    {
        // Arrange
        var product = CreateProduct();
        var originalId = product.Id;
        var originalCreatedAt = product.CreatedAt;

        // Act
        product.Update(
            "Notebook Dell Pro",
            "Notebook 32GB RAM",
            5500m,
            "Computers");

        // Assert
        Assert.Equal(originalId, product.Id);
        Assert.Equal(originalCreatedAt, product.CreatedAt);
        Assert.Equal("Notebook Dell Pro", product.Name);
        Assert.Equal("Notebook 32GB RAM", product.Description);
        Assert.Equal(5500m, product.Price);
        Assert.Equal("Computers", product.Category);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldNotChangeProduct_WhenPriceIsNegative()
    {
        // Arrange
        var product = CreateProduct();

        // Act
        var exception = Assert.Throws<DomainValidationException>(() =>
            product.Update(
                "Notebook Pro",
                "New Description",
                -500m,
                "Computers"));

        // Assert
        Assert.Equal("price", exception.FieldName);
        Assert.Equal("Notebook Dell", product.Name);
        Assert.Equal(4500m, product.Price);
        Assert.Null(product.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldNotChangeProduct_WhenNameIsInvalid()
    {
        var product = CreateProduct();

        var exception = Assert.Throws<DomainValidationException>(() =>
            product.Update("", "Description", 100m, "Electronics"));

        Assert.Equal("name", exception.FieldName);
        Assert.Equal("Notebook Dell", product.Name);
        Assert.Null(product.UpdatedAt);
    }
}