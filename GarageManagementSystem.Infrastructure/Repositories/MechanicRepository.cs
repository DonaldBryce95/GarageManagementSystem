using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Application.Services;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class MechanicRepository : IMechanicRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public MechanicRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Mechanic> AddMechanicAsync(Mechanic mechanic)
    {
      await _dbContext.Mechanics.AddAsync(mechanic);

      await _dbContext.SaveChangesAsync();

      return mechanic;
    }

    public async Task<PagedResult<Mechanic>> GetAllMechanicsAsync(int page, int pageSize)
    {
      var totalCount = await _dbContext.Mechanics.CountAsync();

      var mechanics = await _dbContext.Mechanics.Include(m => m.Bookings).ThenInclude(b => b.MechanicTasks).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      var result = new PagedResult<Mechanic>
      {
        Items = mechanics,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
      };

      return result;
    }

    public async Task<Mechanic?> GetMechanicByIdAsync(int mechanicId)
    {
      return await _dbContext.Mechanics.FirstOrDefaultAsync(m => m.MechanicId == mechanicId);
    }
  }
}