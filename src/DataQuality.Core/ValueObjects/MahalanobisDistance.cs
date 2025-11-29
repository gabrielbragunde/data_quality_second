namespace DataQuality.Core.ValueObjects;

public class MahalanobisDistance
{
    public double OverallDistance { get; set; }
    public double CurvePriceDistance { get; set; }
    public double MarketPriceDistance { get; set; }
    public double CurveInterestRateDistance { get; set; }
    public double MarketInterestRateDistance { get; set; }
}
