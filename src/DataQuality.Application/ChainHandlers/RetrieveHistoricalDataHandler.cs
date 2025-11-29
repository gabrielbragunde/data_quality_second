using DataQuality.Application.Models;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class RetrieveHistoricalDataHandler : ValidationHandlerBase
{
    private readonly IPositionRepository _positionRepository;

    public RetrieveHistoricalDataHandler(IPositionRepository positionRepository)
    {
        _positionRepository = positionRepository;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        foreach (var position in context.NewPositions)
        {
            var historical = await _positionRepository.GetHistoricalPositionsAsync(
                position.Type,
                position.Indexer,
                position.MaturityDate,
                monthsRange: 6
            );

            context.HistoricalPositions[position.Id] = historical;
        }
    }
}
