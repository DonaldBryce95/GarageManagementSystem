using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IMechanicRepository
  {
    Task<Mechanic?> GetMechanicByIdAsync(int mechanicId);
  }
}