using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IPartRepository
  {
    Task<Part> CreatePartAsync(Part part);

    Task<bool> ProductNumberExistsAsync(string productNumber);

    Task<Part?> GetPartByIdAsync(int partId);

    Task<ServiceKit> CreateServiceKitAsync(ServiceKit serviceKit);

    Task<bool> ServiceKitExists(string make, string model);

    Task<ServiceKit?> GetServiceKitByIdAsync(int serviceKitId);

    Task<ServiceKit?> GetServiceKitByMakeAndModelAsync(string make, string model);

    Task<ServiceKitPart> CreateServiceKitPartAsync(ServiceKitPart serviceKitPart);

    Task<ServiceKitPart?> GetServiceKitPartByIdAsync(int serviceKitPartId);
  }
}