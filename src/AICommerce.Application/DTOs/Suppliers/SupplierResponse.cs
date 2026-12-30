namespace AICommerce.Application.DTOs.Suppliers;

public sealed record SupplierResponse(
    Guid Id,
    string CompanyName,
    string TradeName,
    string Document,
    string Email,
    string Phone,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);