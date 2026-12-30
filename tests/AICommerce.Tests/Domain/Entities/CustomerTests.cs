using AICommerce.Domain.Entities;
using AICommerce.Domain.Exceptions;
using Xunit;

namespace AICommerce.Tests.Domain.Entities;

public class CustomerTests
{
    private static Customer CreateCustomer()
    {
        return new Customer(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            "11999999999");
    }

    [Fact]
    public void Constructor_ShouldCreateCustomer_WhenDataIsValid()
    {
        var customer = CreateCustomer();

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("Alex Vieira", customer.Name);
        Assert.Equal("alex@example.com", customer.Email);
        Assert.Equal("12345678900", customer.Document);
        Assert.Equal("11999999999", customer.Phone);
        Assert.True(customer.IsActive);
        Assert.NotEqual(default, customer.CreatedAt);
        Assert.Null(customer.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldThrow_WhenNameIsInvalid(string? name)
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Customer(
                name!,
                "alex@example.com",
                "12345678900",
                "11999999999"));

        Assert.Equal("name", exception.FieldName);
        Assert.Equal("name is required.", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid-email")]
    public void Constructor_ShouldThrow_WhenEmailIsInvalid(string? email)
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Customer(
                "Alex Vieira",
                email!,
                "12345678900",
                "11999999999"));

        Assert.Equal("email", exception.FieldName);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenDocumentIsEmpty()
    {
        var exception = Assert.Throws<DomainValidationException>(() =>
            new Customer(
                "Alex Vieira",
                "alex@example.com",
                "",
                "11999999999"));

        Assert.Equal("document", exception.FieldName);
        Assert.Equal("document is required.", exception.Message);
    }

    [Fact]
    public void Constructor_ShouldAcceptNullPhone()
    {
        var customer = new Customer(
            "Alex Vieira",
            "alex@example.com",
            "12345678900",
            null!);

        Assert.Equal(string.Empty, customer.Phone);
    }

    [Fact]
    public void Update_ShouldUpdateCustomer_WhenDataIsValid()
    {
        var customer = CreateCustomer();

        customer.Update(
            "Alex Vieira Atualizado",
            "alex.updated@example.com",
            "12345678900",
            "11888888888");

        Assert.Equal("Alex Vieira Atualizado", customer.Name);
        Assert.Equal("alex.updated@example.com", customer.Email);
        Assert.Equal("11888888888", customer.Phone);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldPreserveState_WhenEmailIsInvalid()
    {
        var customer = CreateCustomer();

        var exception = Assert.Throws<DomainValidationException>(() =>
            customer.Update(
                "Alex Atualizado",
                "invalid-email",
                "12345678900",
                "11888888888"));

        Assert.Equal("email", exception.FieldName);
        Assert.Equal("Alex Vieira", customer.Name);
        Assert.Equal("alex@example.com", customer.Email);
        Assert.Null(customer.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldSetCustomerAsInactive()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        Assert.False(customer.IsActive);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public void Activate_ShouldSetCustomerAsActive()
    {
        var customer = CreateCustomer();

        customer.Deactivate();
        customer.Activate();

        Assert.True(customer.IsActive);
        Assert.NotNull(customer.UpdatedAt);
    }
}