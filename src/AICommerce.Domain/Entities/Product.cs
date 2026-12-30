using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AICommerce.Domain.Validations;

namespace AICommerce.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public string Category { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Product(
        string name,
        string description,
        decimal price,
        string category)
    {
        DomainValidation.Required(name, nameof(name));
        DomainValidation.Required(category, nameof(category));
        DomainValidation.NonNegative(price, nameof(price));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Category = category.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string description,
        decimal price,
        string category)
    {
        DomainValidation.Required(name, nameof(name));
        DomainValidation.Required(category, nameof(category));
        DomainValidation.NonNegative(price, nameof(price));

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Category = category.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}