using DataQuality.Application.Models;

namespace DataQuality.Application.Interfaces;

public interface IValidationHandler
{
    Task<ValidationContext> HandleAsync(ValidationContext context);
    void SetNext(IValidationHandler next);
}
