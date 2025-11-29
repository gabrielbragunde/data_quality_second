namespace DataQuality.Core.Entities;

public class HistoricalPosition
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Indexer { get; set; } = string.Empty;
    public DateTime MaturityDate { get; set; }
    public decimal CurvePrice { get; set; }
    public decimal MarketPrice { get; set; }
    public decimal CurveInterestRate { get; set; }
    public decimal MarketInterestRate { get; set; }
    public DateTime CreatedAt { get; set; }
}
