using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Xunit;

namespace AICommerce.Tests.Domain.Entities;

public class SupplierTests
{
    private static Supplier CreateSupplier()
    {
        return new Supplier(
            "Tech Solutions LTDA",
            "Tech Solutions",
            "12345678000199",
            "contact@techsolutions.com",
            "1133334444");
    }

    [Fact]
    public void Constructor_ShouldCreateSupplier_WhenDataIsValid()
    {
        var supplier = CreateSupplier();

        Assert.NotEqual(Guid.Empty, supplier.Id);
        Assert.Equal("Tech Solutions LTDA", supplier.CompanyName);
        Assert.Equal("Tech Solutions", supplier.TradeName);
        Assert.Equal("12345678000199", supplier.Document);
        Assert.Equal("contact@techsolutions.com", supplier.Email);
        Assert.Equal("1133334444", supplier.Phone);
        Assert.True(supplier.IsActive);
        Assert.Null(supplier.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrow_WhenCompanyNameIsInvalid(
        string? companyName)
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Supplier(
                companyName!,
                "Tech Solutions",
                "12345678000199",
                "contact@techsolutions.com",
                "1133334444"));

        Assert.Equal("companyName", exception.FieldName);
        Assert.Equal("companyName is required.", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenDocumentIsEmpty()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Supplier(
                "Tech Solutions LTDA",
                "Tech Solutions",
                "",
                "contact@techsolutions.com",
                "1133334444"));

        Assert.Equal("document", exception.FieldName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid-email")]
    public void Constructor_ShouldThrow_WhenEmailIsInvalid(string? email)
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Supplier(
                "Tech Solutions LTDA",
                "Tech Solutions",
                "12345678000199",
                email!,
                "1133334444"));

        Assert.Equal("email", exception.FieldName);
    }

    [Fact]
    public void Constructor_ShouldAcceptOptionalFieldsAsNull()
    {
        var supplier = new Supplier(
            "Tech Solutions LTDA",
            null!,
            "12345678000199",
            "contact@techsolutions.com",
            null!);

        Assert.Equal(string.Empty, supplier.TradeName);
        Assert.Equal(string.Empty, supplier.Phone);
    }

    [Fact]
    public void Update_ShouldUpdateSupplier_WhenDataIsValid()
    {
        var supplier = CreateSupplier();

        supplier.Update(
            "Tech Solutions Brasil LTDA",
            "Tech Brasil",
            "12345678000199",
            "brasil@techsolutions.com",
            "1155556666");

        Assert.Equal("Tech Solutions Brasil LTDA", supplier.CompanyName);
        Assert.Equal("Tech Brasil", supplier.TradeName);
        Assert.Equal("brasil@techsolutions.com", supplier.Email);
        Assert.Equal("1155556666", supplier.Phone);
        Assert.NotNull(supplier.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldPreserveState_WhenEmailIsInvalid()
    {
        var supplier = CreateSupplier();

        var exception = Assert.Throws<DomainValidationException>(() =>
            supplier.Update(
                "Tech Brasil",
                "Tech",
                "12345678000199",
                "invalid-email",
                "1155556666"));

        Assert.Equal("email", exception.FieldName);
        Assert.Equal("Tech Solutions LTDA", supplier.CompanyName);
        Assert.Equal("contact@techsolutions.com", supplier.Email);
        Assert.Null(supplier.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldSetSupplierAsInactive()
    {
        var supplier = CreateSupplier();

        supplier.Deactivate();

        Assert.False(supplier.IsActive);
        Assert.NotNull(supplier.UpdatedAt);
    }

    [Fact]
    public void Activate_ShouldSetSupplierAsActive()
    {
        var supplier = CreateSupplier();

        supplier.Deactivate();
        supplier.Activate();

        Assert.True(supplier.IsActive);
    }
}