using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using DataQuality.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DataQuality.Infrastructure.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly DataQualityDbContext _context;

    public PositionRepository(DataQualityDbContext context)
    {
        _context = context;
    }

    public async Task<List<FixedIncomePosition>> GetNewPositionsByDateAsync(DateTime date)
    {
        return await _context.FixedIncomePositions
            .Where(p => p.Date.Date == date.Date)
            .ToListAsync();
    }

    public async Task<List<HistoricalPosition>> GetHistoricalPositionsAsync(
        string type, 
        string indexer, 
        DateTime maturityDate, 
        int monthsRange)
    {
        var startDate = maturityDate.AddMonths(-monthsRange);
        var endDate = maturityDate.AddMonths(monthsRange);

        return await _context.HistoricalPositions
            .Where(h => h.Type == type &&
                       h.Indexer == indexer &&
                       h.MaturityDate >= startDate &&
                       h.MaturityDate <= endDate)
            .OrderByDescending(h => h.CreatedAt)
            .Take(20) // Maximum 20 records as per requirements
            .ToListAsync();
    }
}
