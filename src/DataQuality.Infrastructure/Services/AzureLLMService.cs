using System.Text;
using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using DataQuality.Core.ValueObjects;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

namespace DataQuality.Infrastructure.Services;

public class AzureLLMService : IAzureLLMService
{
    private readonly AzureOpenAIClient _client;
    private readonly string _deploymentName;

    public AzureLLMService(IConfiguration configuration)
    {
        var endpoint = configuration["AzureOpenAI:Endpoint"] 
            ?? throw new InvalidOperationException("AzureOpenAI:Endpoint not configured");
        var apiKey = configuration["AzureOpenAI:ApiKey"] 
            ?? throw new InvalidOperationException("AzureOpenAI:ApiKey not configured");
        _deploymentName = configuration["AzureOpenAI:DeploymentName"] 
            ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName not configured");

        _client = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
    }

    public async Task<LLMAnalysisResult> AnalyzeDataAsync(
        FixedIncomePosition position, 
        List<HistoricalPosition> historical, 
        double distance)
    {
        var prompt = BuildPrompt(position, historical, distance);

        var chatClient = _client.GetChatClient(_deploymentName);
        
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage("You are a financial data validator specialized in fixed income instruments. Respond only with valid JSON."),
            new UserChatMessage(prompt)
        };

        var chatOptions = new ChatCompletionOptions
        {
            Temperature = 0.3f,
            MaxOutputTokenCount = 500
        };

        var response = await chatClient.CompleteChatAsync(messages, chatOptions);
        var content = response.Value.Content[0].Text;

        try
        {
            var result = JsonSerializer.Deserialize<LLMAnalysisResult>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? new LLMAnalysisResult { Field = null, Error = null };
        }
        catch
        {
            // If JSON parsing fails, return no error
            return new LLMAnalysisResult { Field = null, Error = null };
        }
    }

    private string BuildPrompt(FixedIncomePosition position, List<HistoricalPosition> historical, double distance)
    {
        var sb = new StringBuilder();
        sb.AppendLine("You are a financial data validator. Analyze this fixed income position against historical data.");
        sb.AppendLine();
        sb.AppendLine($"New Position: {JsonSerializer.Serialize(position)}");
        sb.AppendLine();
        sb.AppendLine($"Historical Data (max 20 records): {JsonSerializer.Serialize(historical)}");
        sb.AppendLine();
        sb.AppendLine($"Mahalanobis Distance: {distance:F4}");
        sb.AppendLine();
        sb.AppendLine("If you detect a data quality issue, respond with JSON:");
        sb.AppendLine("{\"field\": \"nome_do_campo\", \"error\": \"descrição_do_erro\"}");
        sb.AppendLine();
        sb.AppendLine("If data is valid, respond with:");
        sb.AppendLine("{\"field\": null, \"error\": null}");
        sb.AppendLine();
        sb.AppendLine("Analyze these fields: CurvePrice, MarketPrice, CurveInterestRate, MarketInterestRate");
        
        return sb.ToString();
    }
}
