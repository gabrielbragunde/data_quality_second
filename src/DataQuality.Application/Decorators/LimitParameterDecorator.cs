using DataQuality.Application.Commands;
using DataQuality.Core.Interfaces;
using MediatR;

namespace DataQuality.Application.Decorators;

public class LimitParameterDecorator : IRequestHandler<ValidatePositionsCommand, Unit>
{
    private readonly IRequestHandler<ValidatePositionsCommand, Unit> _inner;
    private readonly IParameterRepository _parameterRepository;

    public LimitParameterDecorator(
        IRequestHandler<ValidatePositionsCommand, Unit> inner,
        IParameterRepository parameterRepository)
    {
        _inner = inner;
        _parameterRepository = parameterRepository;
    }

    public async Task<Unit> Handle(ValidatePositionsCommand request, CancellationToken cancellationToken)
    {
        var limitValue = await _parameterRepository.GetParameterValueAsync("DistanceLimit");
        
        if (!string.IsNullOrWhiteSpace(limitValue) && double.TryParse(limitValue, out var limit))
        {
            request.DistanceLimit = limit;
        }
        else
        {
            request.DistanceLimit = 3.0; // Default value
        }

        return await _inner.Handle(request, cancellationToken);
    }
}
