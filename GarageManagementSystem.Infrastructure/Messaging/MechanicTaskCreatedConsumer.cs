using GarageManagementSystem.Application.Events;
using GarageManagementSystem.Application.Hubs;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace GarageManagementSystem.Infrastructure.Messaging
{
  public class MechanicTaskCreatedConsumer : IConsumer<MechanicTaskCreatedEvent>
  {
    private readonly IHubContext<MechanicHub> _hubContext;

    private readonly ILogger<MechanicTaskCreatedConsumer> _logger;

    public MechanicTaskCreatedConsumer(IHubContext<MechanicHub> hubContext, ILogger<MechanicTaskCreatedConsumer> logger)
    {
      _hubContext = hubContext;
      _logger = logger;
    }

    public async Task Consume(ConsumeContext<MechanicTaskCreatedEvent> context)
    {
      var message = context.Message;

      await _hubContext.Clients
        .Group($"Mechanic_{message.MechanicId}")
        .SendAsync("MechanicTaskCreated", message);

      _logger.LogInformation(
        "Mechanic task {MechanicTaskId} notification sent to mechanic {MechanicId}",
        message.MechanicTaskId,
        message.MechanicId);

    }
  }
}