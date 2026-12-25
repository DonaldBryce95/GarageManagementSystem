using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicTaskService
  {
    Task<IEnumerable<MechanicTaskDto>> GetAllMechanicTasksByIdAsync(int mechanicId);
  }
}