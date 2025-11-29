using System.Text.Json;
using Azure;
using Azure.Communication.Email;
using DataQuality.Core.Entities;
using DataQuality.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace DataQuality.Infrastructure.Services;

public class AzureEmailService : IEmailService
{
    private readonly EmailClient _emailClient;
    private readonly string _senderAddress;
    private readonly IParameterRepository _parameterRepository;

    public AzureEmailService(IConfiguration configuration, IParameterRepository parameterRepository)
    {
        var connectionString = configuration["AzureCommunicationServices:ConnectionString"]
            ?? throw new InvalidOperationException("AzureCommunicationServices:ConnectionString not configured");
        
        _senderAddress = configuration["AzureCommunicationServices:SenderAddress"]
            ?? "noreply@dataqu ality.com";

        _emailClient = new EmailClient(connectionString);
        _parameterRepository = parameterRepository;
    }

    public async Task SendDivergenceNotificationAsync(DivergenceRecord record)
    {
        var recipientsParam = await _parameterRepository.GetParameterValueAsync("EmailRecipients");
        
        if (string.IsNullOrWhiteSpace(recipientsParam))
        {
            return; // No recipients configured
        }

        var recipients = recipientsParam.Split(';', StringSplitOptions.RemoveEmptyEntries);

        var subject = $"Data Quality Alert - Divergência Detectada - {DateTime.Now:yyyy-MM-dd HH:mm}";
        var htmlContent = BuildEmailHtml(record);

        var emailContent = new EmailContent(subject)
        {
            Html = htmlContent
        };

        var emailRecipients = new EmailRecipients(recipients.Select(r => new EmailAddress(r.Trim())).ToList());
        var emailMessage = new EmailMessage(_senderAddress, emailRecipients, emailContent);

        try
        {
            await _emailClient.SendAsync(WaitUntil.Started, emailMessage);
        }
        catch (Exception ex)
        {
            // Log error but don't throw - email failure shouldn't stop the process
            Console.WriteLine($"Failed to send email: {ex.Message}");
        }
    }

    private string BuildEmailHtml(DivergenceRecord record)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        .container {{ max-width: 800px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #dc3545; color: white; padding: 15px; border-radius: 5px; }}
        .content {{ background-color: #f8f9fa; padding: 20px; margin-top: 20px; border-radius: 5px; }}
        .metric {{ margin: 10px 0; }}
        .label {{ font-weight: bold; }}
        pre {{ background-color: #e9ecef; padding: 10px; border-radius: 3px; overflow-x: auto; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⚠️ Alerta de Qualidade de Dados</h1>
        </div>
        <div class='content'>
            <div class='metric'><span class='label'>Data/Hora:</span> {record.CreatedAt:yyyy-MM-dd HH:mm:ss} UTC</div>
            <div class='metric'><span class='label'>Distância de Mahalanobis:</span> {record.MahalanobisDistance:F4}</div>
            
            <h3>Análise da LLM:</h3>
            <pre>{record.LLMResponse}</pre>
            
            <h3>Dados da Posição:</h3>
            <pre>{JsonSerializer.Serialize(JsonSerializer.Deserialize<object>(record.PositionData), new JsonSerializerOptions { WriteIndented = true })}</pre>
            
            <h3>Dados Históricos:</h3>
            <pre>{JsonSerializer.Serialize(JsonSerializer.Deserialize<object>(record.HistoricalData), new JsonSerializerOptions { WriteIndented = true })}</pre>
        </div>
    </div>
</body>
</html>";
    }
}
