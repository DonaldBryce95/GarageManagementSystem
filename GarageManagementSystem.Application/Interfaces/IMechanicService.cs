using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicService
  {
    Task<IEnumerable<MechanicDto>> GetAllMechanicsAsync();

    Task<MechanicDto> AddMechanicAsync(CreateMechanicDto createMechanicDto);
  }
}