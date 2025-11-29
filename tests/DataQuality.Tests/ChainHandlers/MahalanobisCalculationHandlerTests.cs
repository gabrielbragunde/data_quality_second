using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Commands;
using DataQuality.Application.Models;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using DataQuality.Core.ValueObjects;
using DataQuality.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace DataQuality.Tests.ChainHandlers;

public class MahalanobisCalculationHandlerTests
{
    private readonly IMahalanobisCalculator _calculator;
    private readonly MahalanobisCalculationHandler _handler;

    public MahalanobisCalculationHandlerTests()
    {
        _calculator = new MahalanobisCalculator();
        _handler = new MahalanobisCalculationHandler(_calculator);
    }

    [Theory]
    [InlineData(1500)]
    public async Task HandleAsync_ShouldCalculateDistanceForPositionsWithHistoricalData(decimal newCurvePrice)
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var position = new FixedIncomePosition { Id = positionId, CurvePrice = newCurvePrice };
        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m },
            new() { CurvePrice = 2851m }
        };

        var expectedDistance = new MahalanobisDistance
        {
            OverallDistance = 2.5,
            CurvePriceDistance = 1.2
        };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand(),
            NewPositions = new List<FixedIncomePosition> { position },
            HistoricalPositions = new Dictionary<Guid, List<HistoricalPosition>>
            {
                { positionId, historical }
            }
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.MahalanobisResults.Should().ContainKey(positionId);
        result.MahalanobisResults[positionId].Should().Be(expectedDistance);
    }

    [Fact]
    public async Task HandleAsync_WithoutHistoricalData_SkipsCalculation()
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var position = new FixedIncomePosition { Id = positionId };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand(),
            NewPositions = new List<FixedIncomePosition> { position },
            HistoricalPositions = new Dictionary<Guid, List<HistoricalPosition>>()
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.MahalanobisResults.Should().BeEmpty();
        
    }

    [Fact]
    public async Task HandleAsync_WithEmptyHistorical_SkipsCalculation()
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var position = new FixedIncomePosition { Id = positionId };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand(),
            NewPositions = new List<FixedIncomePosition> { position },
            HistoricalPositions = new Dictionary<Guid, List<HistoricalPosition>>
            {
                { positionId, new List<HistoricalPosition>() }
            }
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.MahalanobisResults.Should().BeEmpty();
    }
}
