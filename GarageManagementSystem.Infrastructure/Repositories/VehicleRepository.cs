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

    public async Task<IEnumerable<Vehicle>> GetAllVehiclesAsync()
    {
      return await _dbContext.Vehicles.Include(v => v.Customer).ToListAsync();
    }

    public async Task<Vehicle?> GetVehicleByIdAndCustomerIdAsync(int vehicleId, int customerId)
    {
      return await _dbContext.Vehicles.FirstOrDefaultAsync(v => v.VehicleId == vehicleId && v.CustomerId == customerId);
    }

    public async Task<Vehicle?> GetVehicleByIdAsync(int vehicleId)
    {
      return await _dbContext.Vehicles.FirstOrDefaultAsync(v => v.VehicleId == vehicleId);
    }

    public async Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle)
    {
      _dbContext.Vehicles.Update(vehicle);

      await _dbContext.SaveChangesAsync();

      return vehicle;
    }
  }
}