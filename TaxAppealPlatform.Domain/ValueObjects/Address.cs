namespace TaxAppealPlatform.Domain.ValueObjects;

/// <summary>
/// Value Object representing a physical address.
/// Value Objects are immutable and defined by their attributes, not identity.
/// Two addresses with the same values are considered equal.
/// 
/// In Clean Architecture, Value Objects have no identity and are embedded in entities.
/// They encapsulate validation rules (e.g., required fields, format validation).
/// </summary>
public sealed class Address : IEquatable<Address>
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }
    public string? UnitNumber { get; }

    public Address(string street, string city, string state, string zipCode, string? unitNumber = null)
    {
        // Value Objects enforce invariants at construction time
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street address is required.", nameof(street));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City is required.", nameof(city));
        if (string.IsNullOrWhiteSpace(state))
            throw new ArgumentException("State is required.", nameof(state));
        if (string.IsNullOrWhiteSpace(zipCode))
            throw new ArgumentException("Zip code is required.", nameof(zipCode));

        Street = street.Trim();
        City = city.Trim();
        State = state.Trim().ToUpperInvariant();
        ZipCode = zipCode.Trim();
        UnitNumber = unitNumber?.Trim();
    }
    /// <summary>
    /// Returns a formatted string representation of the address.
    /// Value Objects can have behavior, not just data.
    /// </summary>
    public override string ToString()
    {
        var unit = string.IsNullOrWhiteSpace(UnitNumber) ? string.Empty : $" #{UnitNumber}";
        return $"{Street}{unit}, {City}, {State} {ZipCode}";
    }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Street == other.Street &&
               City == other.City &&
               State == other.State &&
               ZipCode == other.ZipCode &&
               UnitNumber == other.UnitNumber;
    }

    public override bool Equals(object? obj) => obj is Address other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Street, City, State, ZipCode, UnitNumber);
}

