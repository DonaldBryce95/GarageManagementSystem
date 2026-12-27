using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IPartService
  {
    Task<PartDto> CreatePartAsync(CreatePartDto createPartDto);

    Task<PartDto?> GetPartByIdAsync(int partId);

    Task<ServiceKitDto> CreateServiceKitAsync(CreateServiceKitDto createServiceKitDto);

    Task<ServiceKitDto?> GetServiceKitByIdAsync(int serviceKitId);

    Task<ServiceKitPartDto> CreateServiceKitPartAsync(int serviceKitId, CreateServiceKitPartDto createServiceKitPartDto);

    Task<ServiceKitPartDto?> GetServiceKitPartByIdAsync(int serviceKitPartId);

    Task<ServiceKitDto?> GetServiceKitByMakeAndModelAsync(string make, string model);
  }
}