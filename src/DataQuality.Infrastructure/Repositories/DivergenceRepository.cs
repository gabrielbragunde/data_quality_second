using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using DataQuality.Infrastructure.Data;

namespace DataQuality.Infrastructure.Repositories;

public class DivergenceRepository : IDivergenceRepository
{
    private readonly DataQualityDbContext _context;

    public DivergenceRepository(DataQualityDbContext context)
    {
        _context = context;
    }

    public async Task SaveDivergenceAsync(DivergenceRecord record)
    {
        _context.DivergenceRecords.Add(record);
        await _context.SaveChangesAsync();
    }
}
