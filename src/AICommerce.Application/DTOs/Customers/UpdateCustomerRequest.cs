namespace AICommerce.Application.DTOs.Customers;

public sealed record UpdateCustomerRequest(
    string Name,
    string Email,
    string Document,
    string? Phone
);