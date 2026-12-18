using GarageManagementSystem.Application.Interfaces;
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

    public async Task<Mechanic?> GetMechanicByIdAsync(int mechanicId)
    {
      return await _dbContext.Mechanics.FirstOrDefaultAsync(m => m.MechanicId == mechanicId);
    }
  }
}