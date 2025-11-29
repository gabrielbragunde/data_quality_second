namespace DataQuality.Core.ValueObjects;

public class LLMAnalysisResult
{
    public string? Field { get; set; }
    public string? Error { get; set; }
    public bool HasError => !string.IsNullOrWhiteSpace(Field) && !string.IsNullOrWhiteSpace(Error);
}
