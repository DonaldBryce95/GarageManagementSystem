using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class DashboardRepository : IDashboardRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public DashboardRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<int> GetPendingMechanicTasksAsync()
    {
      return await _dbContext.MechanicTasks.Where(m => m.Status == Domain.Entities.MechanicTaskStatus.Pending).CountAsync();
    }

    public async Task<int> GetTotalCustomersAsync()
    {
      return await _dbContext.Customers.CountAsync();
    }

    public async Task<int> GetTotalVehiclesAsync()
    {
      return await _dbContext.Vehicles.CountAsync();
    }

    public async Task<int> GetUpcomingBookingsAsync()
    {
      return await _dbContext.Bookings.Where(b => b.BookingStatus == Domain.Entities.BookingStatus.Confirmed && b.AppointmentDate >= DateTime.Now).CountAsync();
    }
  }
}