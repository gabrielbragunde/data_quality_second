using DataQuality.Core.Interfaces;
using DataQuality.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DataQuality.Infrastructure.Repositories;

public class ParameterRepository : IParameterRepository
{
    private readonly DataQualityDbContext _context;

    public ParameterRepository(DataQualityDbContext context)
    {
        _context = context;
    }

    public async Task<string?> GetParameterValueAsync(string key)
    {
        var parameter = await _context.ValidationParameters
            .FirstOrDefaultAsync(p => p.ParameterKey == key);

        return parameter?.ParameterValue;
    }
}
