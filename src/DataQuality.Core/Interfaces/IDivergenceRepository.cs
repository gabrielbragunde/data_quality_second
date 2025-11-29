using DataQuality.Core.Entities;

namespace DataQuality.Core.Interfaces;

public interface IDivergenceRepository
{
    Task SaveDivergenceAsync(DivergenceRecord record);
}
