namespace DataQuality.Core.Entities;

public class DivergenceRecord
{
    public Guid Id { get; set; }
    public string PositionData { get; set; } = string.Empty;
    public string HistoricalData { get; set; } = string.Empty;
    public double MahalanobisDistance { get; set; }
    public string LLMResponse { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
