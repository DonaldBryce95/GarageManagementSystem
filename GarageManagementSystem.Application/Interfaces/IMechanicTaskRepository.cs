using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicTaskRepository
  {
    Task SaveAsync(MechanicTask mechanicTask);

    Task CreateAsync(MechanicTask mechanicTask);

    Task<MechanicTask?> GetTaskByBookingIdAsync(int bookingId);

    Task<MechanicTask?> GetTaskByTaskIdAsync(int taskId);

    Task<MechanicTask?> GetTaskDetailsByTaskIdAsync(int taskId);

    Task<IEnumerable<MechanicTask>> GetAllMechanicTasksByIdAsync(int mechanicId);
  }
}