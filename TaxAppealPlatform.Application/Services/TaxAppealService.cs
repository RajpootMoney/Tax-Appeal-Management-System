using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using TaxAppealPlatform.Application.DTOs;
using TaxAppealPlatform.Application.Interfaces;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;

namespace TaxAppealPlatform.Application.Services;

/// <summary>
/// Implementation of ITaxAppealService.
/// This service orchestrates use cases by coordinating repositories and domain logic.
/// 
/// Clean Architecture principles:
/// - Application layer contains use case logic (orchestration)
/// - Domain layer contains business logic (entities)
/// - Infrastructure layer handles persistence (repositories)
/// 
/// This service doesn't know about EF Core, SQL, or any infrastructure concerns.
/// It depends only on interfaces defined in Application layer.
/// </summary>
public class TaxAppealService : ITaxAppealService
{
    private readonly ITaxAppealRepository _appealRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IAgentRepository _agentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper? _mapper;
    private readonly IValidator<FileTaxAppealRequest>? _validator;

    public TaxAppealService(
        ITaxAppealRepository appealRepository,
        IPropertyRepository propertyRepository,
        ICustomerRepository customerRepository,
        IAgentRepository agentRepository,
        IUnitOfWork unitOfWork,
        IMapper? mapper = null,
        IValidator<FileTaxAppealRequest>? validator = null)
    {
        _appealRepository = appealRepository;
        _propertyRepository = propertyRepository;
        _customerRepository = customerRepository;
        _agentRepository = agentRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _validator = validator;
    }

    /// <summary>
    /// Files a new tax appeal.
    /// 
    /// Use case flow:
    /// 1. Validate input (FluentValidation)
    /// 2. Load required entities (property, customer, agent)
    /// 3. Create domain entity (encapsulates business rules)
    /// 4. Execute domain logic (File() method)
    /// 5. Persist changes (Unit of Work)
    /// 6. Handle domain events (if any)
    /// 7. Map to DTO and return
    /// 
    /// Transaction boundary: This entire method executes within a single transaction.
    /// If any step fails, the transaction is rolled back.
    /// </summary>
    public async Task<TaxAppealDto> FileTaxAppealAsync(FileTaxAppealRequest request, CancellationToken cancellationToken = default)
    {
        // Step 1: Validate input
        if (_validator != null)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
        }

        // Step 2: Load required entities (business rule validation)
        var property = await _propertyRepository.GetByIdAsync(request.PropertyId, cancellationToken);
        if (property == null)
            throw new InvalidOperationException($"Property with ID {request.PropertyId} not found.");

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer == null)
            throw new InvalidOperationException($"Customer with ID {request.CustomerId} not found.");

        var agent = await _agentRepository.GetByIdAsync(request.AgentId, cancellationToken);
        if (agent == null)
            throw new InvalidOperationException($"Agent with ID {request.AgentId} not found.");

        // Business rule: Agent must be active
        if (!agent.IsActive)
            throw new InvalidOperationException("Cannot file appeal with an inactive agent.");

        // Business rule: Agent license must be valid
        if (!agent.IsLicenseValid())
            throw new InvalidOperationException("Cannot file appeal with an agent whose license is expired.");

        // Step 3: Create domain entity (domain logic handles invariants)
        var originalTaxAmount = new Money(request.OriginalTaxAmount);
        var appeal = new TaxAppeal(
            request.PropertyId,
            request.CustomerId,
            request.AgentId,
            request.TaxYear,
            originalTaxAmount,
            request.AppealReason);

        // Step 4: Set appealed amount if provided
        if (request.AppealedTaxAmount.HasValue)
        {
            var appealedAmount = new Money(request.AppealedTaxAmount.Value);
            appeal.SetAppealedTaxAmount(appealedAmount);
        }

        // Step 5: Execute domain logic (File the appeal)
        appeal.File(); // This changes status and raises domain events

        // Step 6: Persist changes
        await _appealRepository.AddAsync(appeal, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Step 7: Handle domain events (in a real system, this would be done by infrastructure)
        // For now, we'll handle them in Infrastructure layer after SaveChanges

        // Step 8: Map to DTO and return
        return await MapToDtoAsync(appeal, cancellationToken);
    }

    public async Task<TaxAppealDto?> GetTaxAppealByIdAsync(Guid appealId, CancellationToken cancellationToken = default)
    {
        var appeal = await _appealRepository.GetByIdAsync(appealId, cancellationToken);
        if (appeal == null)
            return null;

        return await MapToDtoAsync(appeal, cancellationToken);
    }

    public async Task<IEnumerable<TaxAppealDto>> GetAppealsByPropertyIdAsync(Guid propertyId, CancellationToken cancellationToken = default)
    {
        var appeals = await _appealRepository.GetByPropertyIdAsync(propertyId, cancellationToken);
        var dtos = new List<TaxAppealDto>();

        foreach (var appeal in appeals)
        {
            dtos.Add(await MapToDtoAsync(appeal, cancellationToken));
        }

        return dtos;
    }

    public async Task<PagedResult<TaxAppealDto>> GetAppealsByStatusAsync(
        string status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!Enum.TryParse<AppealStatus>(status, out var appealStatus))
                throw new ArgumentException($"Invalid status: {status}", nameof(status));

            var (appeals, totalCount) = await _appealRepository.GetByStatusAsync(appealStatus, pageNumber, pageSize, cancellationToken);

            var dtos = new List<TaxAppealDto>();
            foreach (var appeal in appeals)
            {
                try
                {
                    var dto = await MapToDtoAsync(appeal, cancellationToken);
                    dtos.Add(dto);
                }
                catch (Exception ex)
                {
                    // Log but continue with other appeals
                    // In production, you might want to handle this differently
                    System.Diagnostics.Debug.WriteLine($"Error mapping appeal {appeal.Id}: {ex.Message}");
                    // Skip this appeal or add a partial DTO
                }
            }

            return new PagedResult<TaxAppealDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            // Re-throw with more context
            throw new InvalidOperationException($"Error getting appeals by status '{status}': {ex.Message}", ex);
        }
    }

    public async Task<PagedResult<TaxAppealDto>> GetAllAppealsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var (appeals, totalCount) = await _appealRepository.GetAllWithPaginationAsync(pageNumber, pageSize, cancellationToken);

            var dtos = new List<TaxAppealDto>();
            foreach (var appeal in appeals)
            {
                try
                {
                    var dto = await MapToDtoAsync(appeal, cancellationToken);
                    dtos.Add(dto);
                }
                catch (Exception ex)
                {
                    // Log but continue with other appeals
                    System.Diagnostics.Debug.WriteLine($"Error mapping appeal {appeal.Id}: {ex.Message}");
                }
            }

            return new PagedResult<TaxAppealDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error getting all appeals: {ex.Message}", ex);
        }
    }

    public async Task<TaxAppealDto> RecordDecisionAsync(
        Guid appealId,
        decimal finalTaxAmount,
        string? decisionNotes,
        CancellationToken cancellationToken = default)
    {
        var appeal = await _appealRepository.GetByIdAsync(appealId, cancellationToken);
        if (appeal == null)
            throw new InvalidOperationException($"Appeal with ID {appealId} not found.");

        var finalAmount = new Money(finalTaxAmount);
        appeal.RecordDecision(finalAmount, decisionNotes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await MapToDtoAsync(appeal, cancellationToken);
    }

    /// <summary>
    /// Maps a TaxAppeal entity to TaxAppealDto.
    /// This method loads related entities and maps them to DTO properties.
    /// In a production system, this might use AutoMapper with custom resolvers.
    /// </summary>
    private async Task<TaxAppealDto> MapToDtoAsync(TaxAppeal appeal, CancellationToken cancellationToken)
    {
        // Load related entities for mapping (with null safety)
        TaxAppealPlatform.Domain.Entities.Property? property = null;
        TaxAppealPlatform.Domain.Entities.Customer? customer = null;
        TaxAppealPlatform.Domain.Entities.Agent? agent = null;

        try
        {
            property = await _propertyRepository.GetByIdAsync(appeal.PropertyId, cancellationToken);
        }
        catch
        {
            // Property not found - continue with null
        }

        try
        {
            customer = await _customerRepository.GetByIdAsync(appeal.CustomerId, cancellationToken);
        }
        catch
        {
            // Customer not found - continue with null
        }

        try
        {
            agent = await _agentRepository.GetByIdAsync(appeal.AgentId, cancellationToken);
        }
        catch
        {
            // Agent not found - continue with null
        }

        var dto = new TaxAppealDto
        {
            Id = appeal.Id,
            PropertyId = appeal.PropertyId,
            PropertyAddress = property?.PropertyAddress?.ToString() ?? string.Empty,
            CustomerId = appeal.CustomerId,
            CustomerName = customer?.FullName ?? string.Empty,
            AgentId = appeal.AgentId,
            AgentName = agent?.FullName ?? string.Empty,
            TaxYear = appeal.TaxYear,
            Status = appeal.Status.ToString(),
            OriginalTaxAmount = appeal.OriginalTaxAmount?.Amount ?? 0,
            AppealedTaxAmount = appeal.AppealedTaxAmount?.Amount,
            FinalTaxAmount = appeal.FinalTaxAmount?.Amount,
            EstimatedSavings = appeal.CalculateEstimatedSavings()?.Amount,
            ActualSavings = appeal.CalculateActualSavings()?.Amount,
            FiledDate = appeal.FiledDate,
            HearingDate = appeal.HearingDate,
            DecisionDate = appeal.DecisionDate,
            DecisionNotes = appeal.DecisionNotes,
            AppealReason = appeal.AppealReason,
            CreatedAt = appeal.CreatedAt
        };

        return dto;
    }
}

