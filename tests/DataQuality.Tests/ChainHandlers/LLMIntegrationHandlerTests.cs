using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Commands;
using DataQuality.Application.Models;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using DataQuality.Core.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace DataQuality.Tests.ChainHandlers;

public class LLMIntegrationHandlerTests
{
    private readonly Mock<IAzureLLMService> _mockLLMService;
    private readonly LLMIntegrationHandler _handler;

    public LLMIntegrationHandlerTests()
    {
        _mockLLMService = new Mock<IAzureLLMService>();
        _handler = new LLMIntegrationHandler(_mockLLMService.Object);
    }

    [Fact]
    public async Task HandleAsync_WhenDistanceExceedsLimit_CallsLLM()
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var position = new FixedIncomePosition { Id = positionId };
        var historical = new List<HistoricalPosition>
        {
            new() { CurvePrice = 2850m }
        };

        var distance = new MahalanobisDistance { OverallDistance = 5.0 };
        var llmResult = new LLMAnalysisResult { Field = "CurvePrice", Error = "Valor fora do padrão" };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { DistanceLimit = 3.0 },
            NewPositions = new List<FixedIncomePosition> { position },
            HistoricalPositions = new Dictionary<Guid, List<HistoricalPosition>> { { positionId, historical } },
            MahalanobisResults = new Dictionary<Guid, MahalanobisDistance> { { positionId, distance } }
        };

        _mockLLMService
            .Setup(s => s.AnalyzeDataAsync(position, historical, 5.0))
            .ReturnsAsync(llmResult);

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.LLMAnalysisResults.Should().ContainKey(positionId);
        result.LLMAnalysisResults[positionId].Should().Be(llmResult);
        _mockLLMService.Verify(s => s.AnalyzeDataAsync(position, historical, 5.0), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenDistanceBelowLimit_SkipsLLM()
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var position = new FixedIncomePosition { Id = positionId };
        var distance = new MahalanobisDistance { OverallDistance = 2.0 };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { DistanceLimit = 3.0 },
            NewPositions = new List<FixedIncomePosition> { position },
            MahalanobisResults = new Dictionary<Guid, MahalanobisDistance> { { positionId, distance } }
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.LLMAnalysisResults.Should().BeEmpty();
        _mockLLMService.Verify(s => s.AnalyzeDataAsync(It.IsAny<FixedIncomePosition>(), 
            It.IsAny<List<HistoricalPosition>>(), It.IsAny<double>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WithMultiplePositions_OnlyAnalyzesThoseExceedingLimit()
    {
        // Arrange
        var position1Id = Guid.NewGuid();
        var position2Id = Guid.NewGuid();
        var position1 = new FixedIncomePosition { Id = position1Id };
        var position2 = new FixedIncomePosition { Id = position2Id };
        
        var historical1 = new List<HistoricalPosition> { new() };
        var historical2 = new List<HistoricalPosition> { new() };

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { DistanceLimit = 3.0 },
            NewPositions = new List<FixedIncomePosition> { position1, position2 },
            HistoricalPositions = new Dictionary<Guid, List<HistoricalPosition>>
            {
                { position1Id, historical1 },
                { position2Id, historical2 }
            },
            MahalanobisResults = new Dictionary<Guid, MahalanobisDistance>
            {
                { position1Id, new MahalanobisDistance { OverallDistance = 5.0 } }, // Acima
                { position2Id, new MahalanobisDistance { OverallDistance = 2.0 } }  // Abaixo
            }
        };

        _mockLLMService
            .Setup(s => s.AnalyzeDataAsync(position1, historical1, 5.0))
            .ReturnsAsync(new LLMAnalysisResult { Field = "Test", Error = "Error" });

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.LLMAnalysisResults.Should().HaveCount(1);
        result.LLMAnalysisResults.Should().ContainKey(position1Id);
        _mockLLMService.Verify(s => s.AnalyzeDataAsync(position1, historical1, 5.0), Times.Once);
        _mockLLMService.Verify(s => s.AnalyzeDataAsync(position2, It.IsAny<List<HistoricalPosition>>(), It.IsAny<double>()), Times.Never);
    }
}
