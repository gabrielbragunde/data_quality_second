using System.Text.Json;
using DataQuality.Application.Models;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class SaveDivergenceHandler : ValidationHandlerBase
{
    private readonly IDivergenceRepository _divergenceRepository;
    private readonly IEmailService _emailService;

    public SaveDivergenceHandler(IDivergenceRepository divergenceRepository, IEmailService emailService)
    {
        _divergenceRepository = divergenceRepository;
        _emailService = emailService;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        foreach (var position in context.NewPositions)
        {
            if (context.LLMAnalysisResults.TryGetValue(position.Id, out var analysisResult) &&
                analysisResult.HasError)
            {
                var historical = context.HistoricalPositions[position.Id];
                var distance = context.MahalanobisResults[position.Id];

                var divergenceRecord = new DivergenceRecord
                {
                    Id = Guid.NewGuid(),
                    PositionData = JsonSerializer.Serialize(position),
                    HistoricalData = JsonSerializer.Serialize(historical),
                    MahalanobisDistance = distance.OverallDistance,
                    LLMResponse = JsonSerializer.Serialize(analysisResult),
                    CreatedAt = DateTime.UtcNow
                };

                await _divergenceRepository.SaveDivergenceAsync(divergenceRecord);
                await _emailService.SendDivergenceNotificationAsync(divergenceRecord);
                
                context.DivergenceRecords.Add(divergenceRecord);
            }
        }
    }
}
