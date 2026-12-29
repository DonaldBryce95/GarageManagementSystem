using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Mappings;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IVehicleService
  {
    Task<VehicleDto> AddVehicleAsync(int customerId, CreateVehicleDto createVehicleDto);

    Task<VehicleDto> UpdateVehicleAsync(int vehicleId, UpdateVehicleDto updateVehicleDto);

    Task<VehicleDto?> GetVehicleByIdAsync(int vehicleId);

    Task<PagedResult<VehicleDto>> GetAllVehiclesAsync(int page, int pageSize);

    Task<PagedResult<VehicleDto>> SearchVehiclesAsync(int page, int pageSize, string searchTerm);
  }
}