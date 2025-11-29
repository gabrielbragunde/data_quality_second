using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Commands;
using DataQuality.Application.Models;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DataQuality.Tests.ChainHandlers;

public class RetrieveHistoricalDataHandlerTests
{
    private readonly Mock<IPositionRepository> _mockRepository;
    private readonly RetrieveHistoricalDataHandler _handler;

    public RetrieveHistoricalDataHandlerTests()
    {
        _mockRepository = new Mock<IPositionRepository>();
        _handler = new RetrieveHistoricalDataHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldRetrieveHistoricalDataForEachPosition()
    {
        // Arrange
        var positionId1 = Guid.NewGuid();
        var positionId2 = Guid.NewGuid();
        
        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { ValidationDate = DateTime.Today },
            NewPositions = new List<FixedIncomePosition>
            {
                new() { Id = positionId1, Type = "NTN-B", Indexer = "IPCA", MaturityDate = new DateTime(2035, 5, 15) },
                new() { Id = positionId2, Type = "LTN", Indexer = "PRE", MaturityDate = new DateTime(2030, 1, 1) }
            }
        };

        var historicalData1 = new List<HistoricalPosition>
        {
            new() { Type = "NTN-B", Indexer = "IPCA" },
            new() { Type = "NTN-B", Indexer = "IPCA" }
        };

        var historicalData2 = new List<HistoricalPosition>
        {
            new() { Type = "LTN", Indexer = "PRE" }
        };

        _mockRepository
            .Setup(r => r.GetHistoricalPositionsAsync("NTN-B", "IPCA", new DateTime(2035, 5, 15), 6))
            .ReturnsAsync(historicalData1);

        _mockRepository
            .Setup(r => r.GetHistoricalPositionsAsync("LTN", "PRE", new DateTime(2030, 1, 1), 6))
            .ReturnsAsync(historicalData2);

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.HistoricalPositions.Should().HaveCount(2);
        result.HistoricalPositions[positionId1].Should().HaveCount(2);
        result.HistoricalPositions[positionId2].Should().HaveCount(1);
        
        _mockRepository.Verify(r => r.GetHistoricalPositionsAsync("NTN-B", "IPCA", It.IsAny<DateTime>(), 6), Times.Once);
        _mockRepository.Verify(r => r.GetHistoricalPositionsAsync("LTN", "PRE", It.IsAny<DateTime>(), 6), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNoHistoricalData_CreatesEmptyEntries()
    {
        // Arrange
        var positionId = Guid.NewGuid();
        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { ValidationDate = DateTime.Today },
            NewPositions = new List<FixedIncomePosition>
            {
                new() { Id = positionId, Type = "NTN-B", Indexer = "IPCA", MaturityDate = DateTime.Today }
            }
        };

        _mockRepository
            .Setup(r => r.GetHistoricalPositionsAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<int>()))
            .ReturnsAsync(new List<HistoricalPosition>());

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.HistoricalPositions.Should().ContainKey(positionId);
        result.HistoricalPositions[positionId].Should().BeEmpty();
    }
}
