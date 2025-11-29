using DataQuality.Application.ChainHandlers;
using DataQuality.Application.Commands;
using DataQuality.Application.Decorators;
using DataQuality.Application.Factories;
using DataQuality.Application.Handlers;
using DataQuality.Core.Interfaces;
using DataQuality.Infrastructure.Data;
using DataQuality.Infrastructure.Repositories;
using DataQuality.Infrastructure.Services;
using DataQuality.Worker;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=data_quality;Username=postgres;Password=postgres";

builder.Services.AddDbContext<DataQualityDbContext>(options =>
    options.UseNpgsql(connectionString));

// MediatR Configuration
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(ValidatePositionsCommand).Assembly);
});

// Register Command Handler (will be decorated by Scrutor)
builder.Services.AddScoped<ValidatePositionsCommandHandler>();

// Scrutor Decorator Configuration
builder.Services.Decorate<IRequestHandler<ValidatePositionsCommand, Unit>, LimitParameterDecorator>();

// Register Chain Handlers
builder.Services.AddTransient<RetrieveNewPositionsHandler>();
builder.Services.AddTransient<RetrieveHistoricalDataHandler>();
builder.Services.AddTransient<MahalanobisCalculationHandler>();
builder.Services.AddTransient<LLMIntegrationHandler>();
builder.Services.AddTransient<EmailNotificationHandler>();
builder.Services.AddTransient<SaveDivergenceHandler>();

// Register Factory
builder.Services.AddSingleton<ValidationChainFactory>();

// Register Repositories
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<IParameterRepository, ParameterRepository>();
builder.Services.AddScoped<IDivergenceRepository, DivergenceRepository>();

// Register Services
builder.Services.AddSingleton<IMahalanobisCalculator, MahalanobisCalculator>();
builder.Services.AddScoped<IAzureLLMService, AzureLLMService>();
builder.Services.AddScoped<IEmailService, AzureEmailService>();

// Register Background Service
builder.Services.AddHostedService<FixedIncomeValidationWorker>();

var host = builder.Build();

// Ensure database is created (for development)
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DataQualityDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

host.Run();
