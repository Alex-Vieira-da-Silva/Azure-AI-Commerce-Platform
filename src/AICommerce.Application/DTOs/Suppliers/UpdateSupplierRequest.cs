namespace AICommerce.Application.DTOs.Suppliers;

public sealed record UpdateSupplierRequest(
    string CompanyName,
    string? TradeName,
    string Document,
    string Email,
    string? Phone
);