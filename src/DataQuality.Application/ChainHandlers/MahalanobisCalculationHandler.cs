using DataQuality.Application.Models;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class MahalanobisCalculationHandler : ValidationHandlerBase
{
    private readonly IMahalanobisCalculator _calculator;

    public MahalanobisCalculationHandler(IMahalanobisCalculator calculator)
    {
        _calculator = calculator;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        foreach (var position in context.NewPositions)
        {
            if (context.HistoricalPositions.TryGetValue(position.Id, out var historical) && historical.Any())
            {
                var distance = _calculator.CalculateDistance(position, historical);
                context.MahalanobisResults[position.Id] = distance;
            }
        }

        await Task.CompletedTask;
    }
}
