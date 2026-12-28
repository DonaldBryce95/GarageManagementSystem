using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class MechanicTaskRepository : IMechanicTaskRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public MechanicTaskRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task CreateAsync(MechanicTask mechanicTask)
    {
      await _dbContext.MechanicTasks.AddAsync(mechanicTask);

      await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<MechanicTask>> GetAllMechanicTasksByIdAsync(int mechanicId)
    {
      return await _dbContext.MechanicTasks.Where(mt => mt.MechanicId == mechanicId).Include(mt => mt.Booking).ThenInclude(b => b!.Vehicle).ToListAsync();
    }

    public async Task<MechanicTask?> GetTaskByBookingIdAsync(int bookingId)
    {
      return await _dbContext.MechanicTasks.Include(mt => mt.Booking).ThenInclude(b => b!.Vehicle).FirstOrDefaultAsync(mt => mt.BookingId == bookingId);
    }

    public async Task<MechanicTask?> GetTaskByTaskIdAsync(int taskId)
    {
      return await _dbContext.MechanicTasks.FirstOrDefaultAsync(mt => mt.MechanicTaskId == taskId);
    }

    public async Task<MechanicTask?> GetTaskDetailsByTaskIdAsync(int taskId)
    {
      return await _dbContext.MechanicTasks.Include(mt => mt.Booking).ThenInclude(b => b.Vehicle).ThenInclude(mt => mt.Bookings).ThenInclude(b => b.BookingParts).ThenInclude(bp => bp.Part).FirstOrDefaultAsync(mt => mt.MechanicTaskId == taskId);
    }

    public async Task SaveAsync(MechanicTask mechanicTask)
    {      
      await _dbContext.SaveChangesAsync();
    }
  }
}