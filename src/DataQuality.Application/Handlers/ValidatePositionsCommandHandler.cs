using DataQuality.Application.Commands;
using DataQuality.Application.Factories;
using DataQuality.Application.Models;
using MediatR;

namespace DataQuality.Application.Handlers;

public class ValidatePositionsCommandHandler : IRequestHandler<ValidatePositionsCommand, Unit>
{
    private readonly ValidationChainFactory _chainFactory;

    public ValidatePositionsCommandHandler(ValidationChainFactory chainFactory)
    {
        _chainFactory = chainFactory;
    }

    public async Task<Unit> Handle(ValidatePositionsCommand request, CancellationToken cancellationToken)
    {
        var context = new ValidationContext
        {
            Command = request
        };

        var chain = _chainFactory.CreateChain();
        await chain.HandleAsync(context);

        return Unit.Value;
    }
}
