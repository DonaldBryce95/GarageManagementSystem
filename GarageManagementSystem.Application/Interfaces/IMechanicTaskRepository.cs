using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicTaskRepository
  {
    Task SaveAsync(MechanicTask mechanicTask);

    Task SaveAsync(MechanicTask mechanicTask, OutboxMessage outboxMessage);

    Task CreateAsync(MechanicTask mechanicTask, Func<MechanicTask, OutboxMessage> createOutboxMessage);

    Task<MechanicTask?> GetTaskByBookingIdAsync(int bookingId);

    Task<MechanicTask?> GetTaskByTaskIdAsync(int taskId);

    Task<MechanicTask?> GetTaskDetailsByTaskIdAsync(int taskId);

    Task<IEnumerable<MechanicTask>> GetAllMechanicTasksByIdAsync(int mechanicId);
  }
}