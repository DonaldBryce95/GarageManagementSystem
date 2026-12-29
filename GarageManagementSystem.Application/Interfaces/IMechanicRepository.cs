using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicRepository
  {
    Task<Mechanic?> GetMechanicByIdAsync(int mechanicId);

    Task<PagedResult<Mechanic>> GetAllMechanicsAsync(int page, int pageSize);

    Task<Mechanic> AddMechanicAsync(Mechanic mechanic);
  }
}