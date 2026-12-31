using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using GarageManagementSystem.Application.Events;
using System.Text.Json;

namespace GarageManagementSystem.Infrastructure.Services
{
  public class OutboxProcessor
  {
    private readonly ApplicationDbContext _dbContext;

    private readonly IEventPublisher _eventPublisher;

    public OutboxProcessor(ApplicationDbContext dbContext, IEventPublisher eventPublisher)
    {
      _dbContext = dbContext;
      _eventPublisher = eventPublisher;
    }

    public async Task ProcessPendingMessagesAsync()
    {
      var pendingMessages = await _dbContext.OutboxMessages
        .Where(o => o.ProcessedAt == null)
        .ToListAsync();

      foreach(var message in pendingMessages)
      {
        try
        {
          switch(message.Type)
          {
            case nameof(MechanicTaskCreatedEvent):
            {
              var mechanicTaskCreatedEvent = JsonSerializer.Deserialize<MechanicTaskCreatedEvent>(message.Content);

              if(mechanicTaskCreatedEvent is null)
              {
                throw new InvalidOperationException("Failed to deserialize MechanicTaskCreatedEvent.");
              }

              await _eventPublisher.PublishAsync(mechanicTaskCreatedEvent);
              break;
            }

            case nameof(MechanicTaskCompletedEvent):
            {
              var mechanicTaskCompletedEvent =
                  JsonSerializer.Deserialize<MechanicTaskCompletedEvent>(message.Content);

              if(mechanicTaskCompletedEvent is null)
              {
                throw new InvalidOperationException(
                    "Failed to deserialize MechanicTaskCompletedEvent.");
              }

              await _eventPublisher.PublishAsync(mechanicTaskCompletedEvent);
              break;
            }

            default:
              throw new InvalidOperationException($"Unsupported outbox message type: {message.Type}");
          }

          message.ProcessedAt = DateTime.UtcNow;
          message.Error = null;
        }
        catch(Exception ex)
        {
          message.Error = ex.Message;
        }
      }

      await _dbContext.SaveChangesAsync();
    }
  }
}