using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicService
  {
    Task<PagedResult<MechanicDto>> GetAllMechanicsAsync(int page, int pageSize);

    Task<MechanicDto> AddMechanicAsync(CreateMechanicDto createMechanicDto);
  }
}