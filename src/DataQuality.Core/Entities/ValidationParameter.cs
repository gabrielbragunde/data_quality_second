namespace DataQuality.Core.Entities;

public class ValidationParameter
{
    public Guid Id { get; set; }
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterValue { get; set; } = string.Empty;
}
