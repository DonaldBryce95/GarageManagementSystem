using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class PartRepository : IPartRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public PartRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Part> CreatePartAsync(Part part)
    {
      await _dbContext.Parts.AddAsync(part);

      await _dbContext.SaveChangesAsync();

      return part;
    }

    public async Task<ServiceKit> CreateServiceKitAsync(ServiceKit serviceKit)
    {
      await _dbContext.ServiceKits.AddAsync(serviceKit);

      await _dbContext.SaveChangesAsync();

      return serviceKit;
    }

    public async Task<ServiceKitPart> CreateServiceKitPartAsync(ServiceKitPart serviceKitPart)
    {
      await _dbContext.ServiceKitParts.AddAsync(serviceKitPart);

      await _dbContext.SaveChangesAsync();

      return serviceKitPart;
    }

    public async Task<Part?> GetPartByIdAsync(int partId)
    {
      return await _dbContext.Parts.FirstOrDefaultAsync(p => p.PartId == partId);
    }

    public async Task<ServiceKit?> GetServiceKitByIdAsync(int serviceKitId)
    {
      return await _dbContext.ServiceKits.Include(sk => sk.ServiceKitParts).ThenInclude(skp => skp.Part).FirstOrDefaultAsync(sk => sk.ServiceKitId == serviceKitId);
    }

    public async Task<ServiceKit?> GetServiceKitByMakeAndModelAsync(string make, string model)
    {
      return await _dbContext.ServiceKits.Include(sk => sk.ServiceKitParts).ThenInclude(skp => skp.Part).FirstOrDefaultAsync(sk => sk.Make == make && sk.Model == model);
    }

    public async Task<ServiceKitPart?> GetServiceKitPartByIdAsync(int serviceKitPartId)
    {
      return await _dbContext.ServiceKitParts.FirstOrDefaultAsync(skp => skp.ServiceKitPartId == serviceKitPartId);
    }

    public async Task<bool> ProductNumberExistsAsync(string productNumber)
    {
      return await _dbContext.Parts.AnyAsync(p => p.ProductNumber == productNumber);
    }

    public async Task<bool> ServiceKitExists(string make, string model)
    {
      return await _dbContext.ServiceKits.AnyAsync(sk => sk.Make == make && sk.Model == model);
    }
  }
}