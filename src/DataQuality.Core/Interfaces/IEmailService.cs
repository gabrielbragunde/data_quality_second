using DataQuality.Core.Entities;

namespace DataQuality.Core.Interfaces;

public interface IEmailService
{
    Task SendDivergenceNotificationAsync(DivergenceRecord record);
}
