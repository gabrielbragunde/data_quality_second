using DataQuality.Application.Models;
using DataQuality.Core.Interfaces;

namespace DataQuality.Application.ChainHandlers;

public class EmailNotificationHandler : ValidationHandlerBase
{
    private readonly IEmailService _emailService;
    private readonly IParameterRepository _parameterRepository;

    public EmailNotificationHandler(IEmailService emailService, IParameterRepository parameterRepository)
    {
        _emailService = emailService;
        _parameterRepository = parameterRepository;
    }

    protected override async Task ExecuteAsync(ValidationContext context)
    {
        var recipients = await _parameterRepository.GetParameterValueAsync("EmailRecipients");
        
        if (string.IsNullOrWhiteSpace(recipients))
        {
            return; // Skip if no recipients configured
        }

        foreach (var position in context.NewPositions)
        {
            if (context.LLMAnalysisResults.TryGetValue(position.Id, out var analysisResult) &&
                analysisResult.HasError)
            {
                // Email will be sent during divergence save, so we just mark it here
                // The actual sending happens in the last step
            }
        }

        await Task.CompletedTask;
    }
}
