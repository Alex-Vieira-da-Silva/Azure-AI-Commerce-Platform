namespace AICommerce.Application.DTOs.Products;

public sealed record CreateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    string Category
);