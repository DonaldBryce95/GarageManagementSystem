using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicRepository
  {
    Task<Mechanic?> GetMechanicByIdAsync(int mechanicId);

    Task<IEnumerable<Mechanic>> GetAllMechanicsAsync();

    Task<Mechanic> AddMechanicAsync(Mechanic mechanic);
  }
}