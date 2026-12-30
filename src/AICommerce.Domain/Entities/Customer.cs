using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AICommerce.Domain.Validations;

namespace AICommerce.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Document { get; private set; }
    public string Phone { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Customer(
        string name,
        string email,
        string document,
        string phone)
    {
        DomainValidation.Required(name, nameof(name));
        DomainValidation.ValidEmail(email, nameof(email));
        DomainValidation.Required(document, nameof(document));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim();
        Document = document.Trim();
        Phone = phone?.Trim() ?? string.Empty;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string email,
        string document,
        string phone)
    {
        DomainValidation.Required(name, nameof(name));
        DomainValidation.ValidEmail(email, nameof(email));
        DomainValidation.Required(document, nameof(document));

        Name = name.Trim();
        Email = email.Trim();
        Document = document.Trim();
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