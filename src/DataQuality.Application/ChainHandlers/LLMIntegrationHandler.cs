using DataQuality.Application.Models;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class LLMIntegrationHandler : ValidationHandlerBase
{
    private readonly IAzureLLMService _llmService;

    public LLMIntegrationHandler(IAzureLLMService llmService)
    {
        _llmService = llmService;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        foreach (var position in context.NewPositions)
        {
            if (context.MahalanobisResults.TryGetValue(position.Id, out var distance) &&
                distance.OverallDistance > context.Command.DistanceLimit)
            {
                var historical = context.HistoricalPositions[position.Id];
                var analysisResult = await _llmService.AnalyzeDataAsync(position, historical, distance.OverallDistance);
                context.LLMAnalysisResults[position.Id] = analysisResult;
            }
        }
    }
}
