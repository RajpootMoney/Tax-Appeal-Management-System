namespace TaxAppealPlatform.Domain.Common;

/// <summary>
/// Base exception for domain-level errors.
/// Domain exceptions represent business rule violations, not technical errors.
/// They should be caught and translated to user-friendly messages in the presentation layer.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }

    protected DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

