using DataQuality.Application.Commands;
using DataQuality.Core.Entities;
using DataQuality.Core.ValueObjects;

namespace DataQuality.Application.Models;

public class ValidationContext
{
    public ValidatePositionsCommand Command { get; set; } = null!;
    public List<FixedIncomePosition> NewPositions { get; set; } = new();
    public Dictionary<Guid, List<HistoricalPosition>> HistoricalPositions { get; set; } = new();
    public Dictionary<Guid, MahalanobisDistance> MahalanobisResults { get; set; } = new();
    public Dictionary<Guid, LLMAnalysisResult> LLMAnalysisResults { get; set; } = new();
    public List<DivergenceRecord> DivergenceRecords { get; set; } = new();
}
