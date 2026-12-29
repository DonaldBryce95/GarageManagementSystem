using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class VehicleRepository : IVehicleRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public VehicleRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Vehicle> AddVehicleAsync(Vehicle vehicle)
    {
      await _dbContext.Vehicles.AddAsync(vehicle);

      await _dbContext.SaveChangesAsync();

      return vehicle;
    }

    public async Task<PagedResult<Vehicle>> GetAllVehiclesAsync(int page, int pageSize)
    {
      var totalCount = await _dbContext.Vehicles.CountAsync();

      var vehicles = await _dbContext.Vehicles.Include(v => v.Customer).OrderBy(v => v.VehicleId).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      var result = new PagedResult<Vehicle>
      {
        Items = vehicles,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
      };

      return result;
    }

    public async Task<Vehicle?> GetVehicleByIdAndCustomerIdAsync(int vehicleId, int customerId)
    {
      return await _dbContext.Vehicles.FirstOrDefaultAsync(v => v.VehicleId == vehicleId && v.CustomerId == customerId);
    }

    public async Task<Vehicle?> GetVehicleByIdAsync(int vehicleId)
    {
      return await _dbContext.Vehicles.FirstOrDefaultAsync(v => v.VehicleId == vehicleId);
    }

    public async Task<PagedResult<Vehicle>> SearchVehiclesAsync(int page, int pageSize, string searchTerm)
    {
      var totalCount = await _dbContext.Vehicles.Where(v => v.RegistrationNumber.Contains(searchTerm) || v.Make.Contains(searchTerm) || v.Model.Contains(searchTerm)).CountAsync();

      var vehicles = await _dbContext.Vehicles.Where(v => v.RegistrationNumber.Contains(searchTerm) || v.Make.Contains(searchTerm) || v.Model.Contains(searchTerm)).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      var result = new PagedResult<Vehicle>
      {
        Items = vehicles,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
      };

      return result;
    }

    public async Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle)
    {
      _dbContext.Vehicles.Update(vehicle);

      await _dbContext.SaveChangesAsync();

      return vehicle;
    }
  }
}