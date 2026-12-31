using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GarageManagementSystem.Infrastructure.Services
{
  public class OutboxBackgroundService : BackgroundService
  {
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<OutboxBackgroundService> _logger;

    public OutboxBackgroundService(IServiceScopeFactory scopeFactory, ILogger<OutboxBackgroundService> logger)
    {
      _scopeFactory = scopeFactory;
      _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
      while (!stoppingToken.IsCancellationRequested)
      {
        try
        {
          using var scope = _scopeFactory.CreateScope();

          var processor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();

          await processor.ProcessPendingMessagesAsync();
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, "An error occurred while processing outbox messages.");
        }

        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
      }
    }
  }
}