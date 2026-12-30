namespace AICommerce.Domain.Exceptions;

public sealed class DomainValidationException : Exception
{
    public string FieldName { get; }

    public DomainValidationException(
        string fieldName,
        string message)
        : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        FieldName = fieldName;
    }

    public DomainValidationException(
        string fieldName,
        string message,
        Exception innerException)
        : base(message, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        ArgumentNullException.ThrowIfNull(innerException);

        FieldName = fieldName;
    }
}