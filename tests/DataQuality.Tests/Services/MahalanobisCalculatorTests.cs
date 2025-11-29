using DataQuality.Core.Entities;
using DataQuality.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DataQuality.Tests.Services;

public class MahalanobisCalculatorTests
{
    private readonly MahalanobisCalculator _calculator;

    public MahalanobisCalculatorTests()
    {
        _calculator = new MahalanobisCalculator();
    }

    [Fact]
    public void CalculateDistance_WithInsufficientData_ReturnsZeroDistance()
    {
        // Arrange
        var position = new FixedIncomePosition
        {
            CurvePrice = 2850.50m,
            MarketPrice = 2855.00m,
            CurveInterestRate = 6.25m,
            MarketInterestRate = 6.30m
        };

        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m }
        };

        // Act
        var result = _calculator.CalculateDistance(position, historical);

        // Assert
        result.OverallDistance.Should().Be(0);
        result.CurvePriceDistance.Should().Be(0);
        result.MarketPriceDistance.Should().Be(0);
    }

    [Fact]
    public void CalculateDistance_WithValidHistoricalData_CalculatesDistance()
    {
        // Arrange
        var position = new FixedIncomePosition
        {
            CurvePrice = 2900.00m, // Valor bem diferente da média
            MarketPrice = 2905.00m,
            CurveInterestRate = 7.00m,
            MarketInterestRate = 7.05m
        };

        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m },
            new() { CurvePrice = 2851m, MarketPrice = 2856m, CurveInterestRate = 6.26m, MarketInterestRate = 6.31m },
            new() { CurvePrice = 2852m, MarketPrice = 2857m, CurveInterestRate = 6.27m, MarketInterestRate = 6.32m },
            new() { CurvePrice = 2853m, MarketPrice = 2858m, CurveInterestRate = 6.28m, MarketInterestRate = 6.33m },
            new() { CurvePrice = 2854m, MarketPrice = 2859m, CurveInterestRate = 6.29m, MarketInterestRate = 6.34m }
        };

        // Act
        var result = _calculator.CalculateDistance(position, historical);

        // Assert
        result.OverallDistance.Should().BeGreaterThan(0);
        result.CurvePriceDistance.Should().BeGreaterThan(0);
        result.MarketPriceDistance.Should().BeGreaterThan(0);
        result.CurveInterestRateDistance.Should().BeGreaterThan(0);
        result.MarketInterestRateDistance.Should().BeGreaterThan(0);
    }

    [Fact]
    public void CalculateDistance_WithSimilarValues_ReturnsLowDistance()
    {
        // Arrange
        var position = new FixedIncomePosition
        {
            CurvePrice = 2851.5m,
            MarketPrice = 2856.5m,
            CurveInterestRate = 6.26m,
            MarketInterestRate = 6.31m
        };

        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m },
            new() { CurvePrice = 2851m, MarketPrice = 2856m, CurveInterestRate = 6.26m, MarketInterestRate = 6.31m },
            new() { CurvePrice = 2852m, MarketPrice = 2857m, CurveInterestRate = 6.27m, MarketInterestRate = 6.32m }
        };

        // Act
        var result = _calculator.CalculateDistance(position, historical);

        // Assert
        // Com valores similares mas com alguma variância, deve haver alguma distância calculável
        result.OverallDistance.Should().BeGreaterThan(0);
        result.OverallDistance.Should().BeLessThan(10.0); // Distância moderada para valores similares
    }

    [Fact]
    public void CalculateDistance_WithEmptyHistorical_ReturnsZeroDistance()
    {
        // Arrange
        var position = new FixedIncomePosition
        {
            CurvePrice = 2850.50m,
            MarketPrice = 2855.00m,
            CurveInterestRate = 6.25m,
            MarketInterestRate = 6.30m
        };

        var historical = new List<HistoricalPosition>();

        // Act
        var result = _calculator.CalculateDistance(position, historical);

        // Assert
        result.OverallDistance.Should().Be(0);
    }

    [Fact]
    public void CalculateDistance_WithIdenticalValues_HandlesZeroVariance()
    {
        // Arrange
        var position = new FixedIncomePosition
        {
            CurvePrice = 2850m,
            MarketPrice = 2855m,
            CurveInterestRate = 6.25m,
            MarketInterestRate = 6.30m
        };

        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m },
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m },
            new() { CurvePrice = 2850m, MarketPrice = 2855m, CurveInterestRate = 6.25m, MarketInterestRate = 6.30m }
        };

        // Act
        var result = _calculator.CalculateDistance(position, historical);

        // Assert
        // Com valores idênticos e variância zero, matematicamente resulta em NaN ao calcular distância de Mahalanobis
        // O cálculo alternativo (L2 Norm) deve retornar 0 quando os valores são idênticos
        result.OverallDistance.Should().Be(0);
    }
}
