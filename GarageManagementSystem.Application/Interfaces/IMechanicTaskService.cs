using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicTaskService
  {
    Task<IEnumerable<MechanicTaskDto>> GetAllMechanicTasksByIdAsync(int mechanicId);

    Task<MechanicTaskDto> AcceptTaskAsync(int mechanicId, int taskId);

    Task<MechanicTaskDetailsDto?> GetTaskDetailsByTaskIdAsync(int taskId, int mechanicId);

    Task CompleteTaskAsync(int taskId, int mechanicId, CompleteTaskDto completeTaskDto);
  }
}