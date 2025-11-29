using DataQuality.Core.Entities;
using DataQuality.Core.ValueObjects;

namespace DataQuality.Core.Interfaces;

public interface IMahalanobisCalculator
{
    MahalanobisDistance CalculateDistance(FixedIncomePosition position, List<HistoricalPosition> historical);
}
