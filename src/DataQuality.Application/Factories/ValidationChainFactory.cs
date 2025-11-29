using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DataQuality.Application.Factories;

public class ValidationChainFactory
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationChainFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IValidationHandler CreateChain()
    {
        var step1 = _serviceProvider.GetRequiredService<RetrieveNewPositionsHandler>();
        var step2 = _serviceProvider.GetRequiredService<RetrieveHistoricalDataHandler>();
        var step3 = _serviceProvider.GetRequiredService<MahalanobisCalculationHandler>();
        var step4 = _serviceProvider.GetRequiredService<LLMIntegrationHandler>();
        var step5 = _serviceProvider.GetRequiredService<EmailNotificationHandler>();
        var step6 = _serviceProvider.GetRequiredService<SaveDivergenceHandler>();

        step1.SetNext(step2);
        step2.SetNext(step3);
        step3.SetNext(step4);
        step4.SetNext(step5);
        step5.SetNext(step6);

        return step1;
    }
}
