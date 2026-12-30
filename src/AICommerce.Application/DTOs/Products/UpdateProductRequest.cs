namespace AICommerce.Application.DTOs.Products;

public sealed record UpdateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    string Category
);