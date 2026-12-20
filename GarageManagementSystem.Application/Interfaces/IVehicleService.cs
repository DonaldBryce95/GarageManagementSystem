using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IVehicleService
  {
    Task<VehicleDto> AddVehicleAsync(int customerId, CreateVehicleDto createVehicleDto);

    Task<VehicleDto> UpdateVehicleAsync(int vehicleId, UpdateVehicleDto updateVehicleDto);

    Task<VehicleDto?> GetVehicleByIdAsync(int vehicleId);

    Task<IEnumerable<VehicleDto>> GetAllVehiclesAsync();
  }
}