using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Commands;
using DataQuality.Application.Models;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DataQuality.Tests.ChainHandlers;

public class RetrieveNewPositionsHandlerTests
{
    private readonly Mock<IPositionRepository> _mockRepository;
    private readonly RetrieveNewPositionsHandler _handler;

    public RetrieveNewPositionsHandlerTests()
    {
        _mockRepository = new Mock<IPositionRepository>();
        _handler = new RetrieveNewPositionsHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldRetrievePositionsByDate()
    {
        // Arrange
        var testDate = new DateTime(2024, 11, 29);
        var expectedPositions = new List<FixedIncomePosition>
        {
            new() { Id = Guid.NewGuid(), Date = testDate, Type = "NTN-B", Indexer = "IPCA" },
            new() { Id = Guid.NewGuid(), Date = testDate, Type = "LTN", Indexer = "PRE" }
        };

        _mockRepository
            .Setup(r => r.GetNewPositionsByDateAsync(testDate))
            .ReturnsAsync(expectedPositions);

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { ValidationDate = testDate }
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.NewPositions.Should().HaveCount(2);
        result.NewPositions.Should().BeEquivalentTo(expectedPositions);
        _mockRepository.Verify(r => r.GetNewPositionsByDateAsync(testDate), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNoPositions_ReturnsEmptyList()
    {
        // Arrange
        var testDate = new DateTime(2024, 11, 29);
        _mockRepository
            .Setup(r => r.GetNewPositionsByDateAsync(testDate))
            .ReturnsAsync(new List<FixedIncomePosition>());

        var context = new ValidationContext
        {
            Command = new ValidatePositionsCommand { ValidationDate = testDate }
        };

        // Act
        var result = await _handler.HandleAsync(context);

        // Assert
        result.NewPositions.Should().BeEmpty();
    }
}
