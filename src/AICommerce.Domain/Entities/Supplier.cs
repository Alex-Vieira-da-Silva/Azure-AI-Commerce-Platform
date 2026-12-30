using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AICommerce.Domain.Validations;

namespace AICommerce.Domain.Entities;

public class Supplier
{
    public Guid Id { get; private set; }
    public string CompanyName { get; private set; }
    public string TradeName { get; private set; }
    public string Document { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Supplier(
        string companyName,
        string tradeName,
        string document,
        string email,
        string phone)
    {
        DomainValidation.Required(companyName, nameof(companyName));
        DomainValidation.Required(document, nameof(document));
        DomainValidation.ValidEmail(email, nameof(email));

        Id = Guid.NewGuid();
        CompanyName = companyName.Trim();
        TradeName = tradeName?.Trim() ?? string.Empty;
        Document = document.Trim();
        Email = email.Trim();
        Phone = phone?.Trim() ?? string.Empty;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string companyName,
        string tradeName,
        string document,
        string email,
        string phone)
    {
        DomainValidation.Required(companyName, nameof(companyName));
        DomainValidation.Required(document, nameof(document));
        DomainValidation.ValidEmail(email, nameof(email));

        CompanyName = companyName.Trim();
        TradeName = tradeName?.Trim() ?? string.Empty;
        Document = document.Trim();
        Email = email.Trim();
        Phone = phone?.Trim() ?? string.Empty;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}