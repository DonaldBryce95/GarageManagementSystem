using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IVehicleRepository
  {
    Task<Vehicle> AddVehicleAsync(Vehicle vehicle);

    Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle);

    Task<Vehicle?> GetVehicleByIdAsync(int vehicleId);

    Task<Vehicle?> GetVehicleByIdAndCustomerIdAsync(int vehicleId, int customerId);

    Task<IEnumerable<Vehicle>> GetAllVehiclesAsync();
  }
}