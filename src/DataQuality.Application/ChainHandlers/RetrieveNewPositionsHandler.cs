using DataQuality.Application.Models;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class RetrieveNewPositionsHandler : ValidationHandlerBase
{
    private readonly IPositionRepository _positionRepository;

    public RetrieveNewPositionsHandler(IPositionRepository positionRepository)
    {
        _positionRepository = positionRepository;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        context.NewPositions = await _positionRepository.GetNewPositionsByDateAsync(context.Command.ValidationDate);
    }
}
