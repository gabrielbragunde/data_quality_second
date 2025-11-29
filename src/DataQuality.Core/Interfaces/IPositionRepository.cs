using DataQuality.Core.Entities;

namespace DataQuality.Core.Interfaces;

public interface IPositionRepository
{
    Task<List<FixedIncomePosition>> GetNewPositionsByDateAsync(DateTime date);
    Task<List<HistoricalPosition>> GetHistoricalPositionsAsync(string type, string indexer, DateTime maturityDate, int monthsRange);
}
