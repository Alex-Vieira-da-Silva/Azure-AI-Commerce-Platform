using AICommerce.Domain.Exceptions;

namespace AICommerce.Domain.Validations;

public static class DomainValidation
{
    public static void Required(
        string? value,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException(
                fieldName,
                $"{fieldName} is required.");
        }
    }

    public static void NonNegative(
        decimal value,
        string fieldName)
    {
        if (value < 0)
        {
            throw new DomainValidationException(
                fieldName,
                $"{fieldName} cannot be negative.");
        }
    }

    public static void ValidEmail(
        string? email,
        string fieldName)
    {
        Required(email, fieldName);

        if (!email!.Contains('@'))
        {
            throw new DomainValidationException(
                fieldName,
                $"{fieldName} is invalid.");
        }
    }
}