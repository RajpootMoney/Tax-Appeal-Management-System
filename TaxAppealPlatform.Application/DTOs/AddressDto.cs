namespace TaxAppealPlatform.Application.DTOs;

/// <summary>
/// Data Transfer Object for Address.
/// DTOs are used to transfer data between layers without exposing domain entities.
/// This follows Clean Architecture principle: Presentation layer should not depend on Domain entities.
/// 
/// DTOs are simple data containers with no business logic - all validation happens in validators.
/// </summary>
public class AddressDto
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string? UnitNumber { get; set; }
}

