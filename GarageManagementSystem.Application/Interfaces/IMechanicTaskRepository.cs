using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicTaskRepository
  {
    Task SaveAsync(MechanicTask mechanicTask);

    Task<MechanicTask?> GetTaskByBookingIdAsync(int bookingId);
  }
}