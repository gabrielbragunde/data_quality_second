using MediatR;

namespace DataQuality.Application.Commands;

public class ValidatePositionsCommand : IRequest<Unit>
{
    public DateTime ValidationDate { get; set; }
    public double DistanceLimit { get; set; }
}
