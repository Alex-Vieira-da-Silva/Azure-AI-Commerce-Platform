namespace AICommerce.Application.DTOs.Products;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Category,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);