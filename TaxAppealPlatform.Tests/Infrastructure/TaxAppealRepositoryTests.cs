using Microsoft.EntityFrameworkCore;
using TaxAppealPlatform.Domain.Entities;
using TaxAppealPlatform.Domain.ValueObjects;
using TaxAppealPlatform.Infrastructure.Data;
using TaxAppealPlatform.Infrastructure.Repositories;
using Xunit;

namespace TaxAppealPlatform.Tests.Infrastructure;

/// <summary>
/// Integration tests for TaxAppealRepository.
/// Tests repository implementation with in-memory database.
/// 
/// These tests verify that repositories work correctly with EF Core.
/// </summary>
public class TaxAppealRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly TaxAppealRepository _repository;

    public TaxAppealRepositoryTests()
    {
        // Use in-memory database for testing
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new TaxAppealRepository(_context);
    }

    [Fact]
    public async Task GetByAgentIdAsync_WhenAppealsExist_ShouldReturnAppeals()
    {
        // Arrange
        var agentId = Guid.NewGuid();
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var appeal1 = new TaxAppeal(propertyId, customerId, agentId, 2023, new Money(10000m));
        var appeal2 = new TaxAppeal(propertyId, customerId, agentId, 2022, new Money(9500m));
        var otherAgentId = Guid.NewGuid();
        var appeal3 = new TaxAppeal(propertyId, customerId, otherAgentId, 2023, new Money(11000m));

        _context.TaxAppeals.AddRange(appeal1, appeal2, appeal3);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByAgentIdAsync(agentId);

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, a => Assert.Equal(agentId, a.AgentId));
    }

    [Fact]
    public async Task GetByAgentIdAsync_WhenNoAppealsExist_ShouldReturnEmpty()
    {
        // Arrange
        var agentId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByAgentIdAsync(agentId);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_WhenValidAppeal_ShouldSaveToDatabase()
    {
        // Arrange
        var propertyId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var agentId = Guid.NewGuid();
        var appeal = new TaxAppeal(propertyId, customerId, agentId, 2023, new Money(10000m));

        // Act
        await _repository.AddAsync(appeal);
        await _context.SaveChangesAsync();

        // Assert
        var savedAppeal = await _context.TaxAppeals.FindAsync(appeal.Id);
        Assert.NotNull(savedAppeal);
        Assert.Equal(appeal.Id, savedAppeal!.Id);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

