namespace AICommerce.Application.DTOs.Customers;

public sealed record CustomerResponse(
    Guid Id,
    string Name,
    string Email,
    string Document,
    string Phone,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);