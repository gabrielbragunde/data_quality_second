using DataQuality.Application.Interfaces;
using DataQuality.Application.Models;

namespace DataQuality.Application.ChainHandlers;

public abstract class ValidationHandlerBase : IValidationHandler
{
    private IValidationHandler? _next;

    public void SetNext(IValidationHandler next)
    {
        _next = next;
    }

    public async Task<ValidationContext> HandleAsync(ValidationContext context)
    {
        await ExecuteAsync(context);

        if (_next != null)
        {
            return await _next.HandleAsync(context);
        }

        return context;
    }

    protected abstract Task ExecuteAsync(ValidationContext context);
}
