using AutoMapper;
using TaxAppealPlatform.Application.DTOs;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Infrastructure.Mapping;

/// <summary>
/// AutoMapper profile for mapping between Domain entities and DTOs.
/// 
/// AutoMapper profiles are registered in Infrastructure layer but define mappings
/// that are used by Application layer. This follows Clean Architecture: mapping
/// configuration is infrastructure, but usage is in Application.
/// 
/// Mapping strategy:
/// - Domain entities -> DTOs: Used when returning data to Presentation layer
/// - DTOs -> Domain entities: Used when creating entities from user input
/// - Value Objects: Mapped manually or with custom resolvers
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Agent mappings
        CreateMap<Agent, AgentDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.IsLicenseValid, opt => opt.MapFrom(src => src.IsLicenseValid()));

        // Customer mappings
        CreateMap<Customer, CustomerDto>()
            .ForMember(dest => dest.MailingAddress, opt => opt.MapFrom(src => new AddressDto
            {
                Street = src.MailingAddress.Street,
                City = src.MailingAddress.City,
                State = src.MailingAddress.State,
                ZipCode = src.MailingAddress.ZipCode,
                UnitNumber = src.MailingAddress.UnitNumber
            }));

        // Property mappings
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.PropertyAddress, opt => opt.MapFrom(src => new AddressDto
            {
                Street = src.PropertyAddress.Street,
                City = src.PropertyAddress.City,
                State = src.PropertyAddress.State,
                ZipCode = src.PropertyAddress.ZipCode,
                UnitNumber = src.PropertyAddress.UnitNumber
            }))
            .ForMember(dest => dest.AssessedValue, opt => opt.MapFrom(src => src.AssessedValue.Amount))
            .ForMember(dest => dest.CurrentTaxAmount, opt => opt.MapFrom(src => src.CurrentTaxAmount.Amount))
            .ForMember(dest => dest.TaxRate, opt => opt.MapFrom(src => src.CalculateTaxRate()));

        // TaxAppeal mappings are handled manually in TaxAppealService
        // because they require loading related entities
    }
}

