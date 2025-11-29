using DataQuality.Core.Entities;
using DataQuality.Core.ValueObjects;

namespace DataQuality.Core.Interfaces;

public interface IAzureLLMService
{
    Task<LLMAnalysisResult> AnalyzeDataAsync(FixedIncomePosition position, List<HistoricalPosition> historical, double distance);
}
