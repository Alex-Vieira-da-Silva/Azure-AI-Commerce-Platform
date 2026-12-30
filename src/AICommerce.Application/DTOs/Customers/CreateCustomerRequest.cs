namespace AICommerce.Application.DTOs.Customers;

public sealed record CreateCustomerRequest(
    string Name,
    string Email,
    string Document,
    string? Phone
);
