using DataQuality.Core.Entities;
using DataQuality.Infrastructure.Data;
using DataQuality.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DataQuality.Tests.Repositories;

public class PositionRepositoryTests : IDisposable
{
    private readonly DataQualityDbContext _context;
    private readonly PositionRepository _repository;

    public PositionRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<DataQualityDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DataQualityDbContext(options);
        _repository = new PositionRepository(_context);
    }

    [Fact]
    public async Task GetNewPositionsByDateAsync_ReturnsPositionsForSpecificDate()
    {
        // Arrange
        var targetDate = new DateTime(2024, 11, 29);
        var otherDate = new DateTime(2024, 11, 28);

        _context.FixedIncomePositions.AddRange(
            new FixedIncomePosition { Id = Guid.NewGuid(), Date = targetDate, Type = "NTN-B" },
            new FixedIncomePosition { Id = Guid.NewGuid(), Date = targetDate, Type = "LTN" },
            new FixedIncomePosition { Id = Guid.NewGuid(), Date = otherDate, Type = "NTN-F" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetNewPositionsByDateAsync(targetDate);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(p => p.Date.Date.Should().Be(targetDate.Date));
    }

    [Fact]
    public async Task GetHistoricalPositionsAsync_ReturnsMax20Records()
    {
        // Arrange
        var maturityDate = new DateTime(2035, 5, 15);
        
        // Adicionar 25 registros históricos
        var historicalPositions = Enumerable.Range(1, 25).Select(i => new HistoricalPosition
        {
            Id = Guid.NewGuid(),
            Type = "NTN-B",
            Indexer = "IPCA",
            MaturityDate = maturityDate.AddDays(i),
            CreatedAt = DateTime.UtcNow.AddDays(-i)
        }).ToList();

        _context.HistoricalPositions.AddRange(historicalPositions);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetHistoricalPositionsAsync("NTN-B", "IPCA", maturityDate, 6);

        // Assert
        result.Should().HaveCount(20); // Máximo 20 registros
    }

    [Fact]
    public async Task GetHistoricalPositionsAsync_FiltersByTypeAndIndexer()
    {
        // Arrange
        var maturityDate = new DateTime(2035, 5, 15);

        _context.HistoricalPositions.AddRange(
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = maturityDate, CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = maturityDate, CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "LTN", Indexer = "PRE", MaturityDate = maturityDate, CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "PREFIXADO", MaturityDate = maturityDate, CreatedAt = DateTime.UtcNow }
        );
        await _context.SaveChangesAsync();


        // Act
        var result = await _repository.GetHistoricalPositionsAsync("NTN-B", "IPCA", maturityDate, 6);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(p =>
        {
            p.Type.Should().Be("NTN-B");
            p.Indexer.Should().Be("IPCA");
        });
    }

    [Fact]
    public async Task GetHistoricalPositionsAsync_FiltersMaturityDateWithinRange()
    {
        // Arrange
        var targetMaturityDate = new DateTime(2035, 5, 15);
        var sixMonthsBefore = targetMaturityDate.AddMonths(-6);
        var sixMonthsAfter = targetMaturityDate.AddMonths(6);

        _context.HistoricalPositions.AddRange(
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = targetMaturityDate, CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = sixMonthsBefore.AddDays(1), CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = sixMonthsAfter.AddDays(-1), CreatedAt = DateTime.UtcNow },
            new HistoricalPosition { Id = Guid.NewGuid(), Type = "NTN-B", Indexer = "IPCA", MaturityDate = sixMonthsBefore.AddDays(-30), CreatedAt = DateTime.UtcNow } // Fora do range
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetHistoricalPositionsAsync("NTN-B", "IPCA", targetMaturityDate, 6);

        // Assert
        result.Should().HaveCount(3); // Apenas os 3 dentro do range de ±6 meses
        result.Should().AllSatisfy(p =>
        {
            p.MaturityDate.Should().BeOnOrAfter(sixMonthsBefore);
            p.MaturityDate.Should().BeOnOrBefore(sixMonthsAfter);
        });
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
