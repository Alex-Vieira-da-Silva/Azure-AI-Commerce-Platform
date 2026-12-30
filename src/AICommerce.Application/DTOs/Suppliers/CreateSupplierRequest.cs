namespace AICommerce.Application.DTOs.Suppliers;

public sealed record CreateSupplierRequest(
    string CompanyName,
    string? TradeName,
    string Document,
    string Email,
    string? Phone
);