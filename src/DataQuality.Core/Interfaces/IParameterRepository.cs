namespace DataQuality.Core.Interfaces;

public interface IParameterRepository
{
    Task<string?> GetParameterValueAsync(string key);
}
