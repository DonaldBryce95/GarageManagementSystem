using GarageManagementSystem.Application.Events;
using GarageManagementSystem.Application.Hubs;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace GarageManagementSystem.Infrastructure.Messaging
{
  public class MechanicTaskCompletedConsumer : IConsumer<MechanicTaskCompletedEvent>
  {
    private readonly IHubContext<StaffHub> _hubContext;

    private readonly ILogger<MechanicTaskCompletedConsumer> _logger;

    public MechanicTaskCompletedConsumer(IHubContext<StaffHub> hubContext, ILogger<MechanicTaskCompletedConsumer> logger)
    {
      _hubContext = hubContext;
      _logger = logger;
    }

    public async Task Consume(ConsumeContext<MechanicTaskCompletedEvent> context)
    {
      var message = context.Message;

      await _hubContext.Clients.All.SendAsync("TaskCompleted", message);

      _logger.LogInformation(
        "Mechanic task {MechanicTaskId} completed.",
        message.MechanicTaskId
      );
    }
  }
}