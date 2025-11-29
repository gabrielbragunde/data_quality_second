using DataQuality.Application.Commands;
using MediatR;

namespace DataQuality.Worker;

public class FixedIncomeValidationWorker : BackgroundService
{
    private readonly ILogger<FixedIncomeValidationWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public FixedIncomeValidationWorker(
        ILogger<FixedIncomeValidationWorker> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Fixed Income Validation Worker started at: {time}", DateTimeOffset.Now);

        var intervalMinutes = _configuration.GetValue<int>("Worker:IntervalMinutes", 60);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation("Starting validation process at: {time}", DateTimeOffset.Now);

                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var command = new ValidatePositionsCommand
                {
                    ValidationDate = DateTime.Today
                };

                await mediator.Send(command, stoppingToken);

                _logger.LogInformation("Validation process completed successfully at: {time}", DateTimeOffset.Now);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during validation process");
            }

            await Task.Delay(TimeSpan.FromMinutes(intervalMinutes), stoppingToken);
        }

        _logger.LogInformation("Fixed Income Validation Worker stopped at: {time}", DateTimeOffset.Now);
    }
}
