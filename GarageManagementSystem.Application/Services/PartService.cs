using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Services
{
  public class PartService : IPartService
  {
    private readonly IPartRepository _partRepository;

    private readonly IMapper _mapper;

    public PartService(IPartRepository partRepository, IMapper mapper)
    {
      _partRepository = partRepository;
      _mapper = mapper;
    }

    public async Task<PartDto> CreatePartAsync(CreatePartDto createPartDto)
    {
      ArgumentNullException.ThrowIfNull(createPartDto);
      ArgumentException.ThrowIfNullOrWhiteSpace(createPartDto.ProductName);
      ArgumentException.ThrowIfNullOrWhiteSpace(createPartDto.ProductNumber);

      var name = createPartDto.ProductName.Trim();
      var productNumber = createPartDto.ProductNumber.Trim();

      name = name.ToUpperInvariant();
      productNumber = productNumber.ToUpperInvariant();

      var partNumberExists = await _partRepository.ProductNumberExistsAsync(productNumber);

      if(partNumberExists)
      {
        throw new InvalidOperationException($"A part with the Product Number: {productNumber} already exists");
      }

      var part = new Part
      {
        ProductName = name,
        ProductNumber = productNumber,
        StockQuantity = createPartDto.StockQuantity
      };

      var newPart = await _partRepository.CreatePartAsync(part);

      return _mapper.Map<PartDto>(newPart);
    }

    public async Task<ServiceKitDto> CreateServiceKitAsync(CreateServiceKitDto createServiceKitDto)
    {
      ArgumentNullException.ThrowIfNull(createServiceKitDto);
      ArgumentException.ThrowIfNullOrWhiteSpace(createServiceKitDto.Make);
      ArgumentException.ThrowIfNullOrWhiteSpace(createServiceKitDto.Model);

      string make = createServiceKitDto.Make.Trim();
      string model = createServiceKitDto.Model.Trim();

      make = make.ToUpperInvariant();
      model = model.ToUpperInvariant();

      var kitExists = await _partRepository.ServiceKitExists(make, model);

      if(kitExists)
      {
        throw new InvalidOperationException("Service kit already exists.");
      }

      var serviceKit = new ServiceKit
      {
        Make = make,
        Model = model
      };

      var createdServiceKit = await _partRepository.CreateServiceKitAsync(serviceKit);

      return _mapper.Map<ServiceKitDto>(createdServiceKit);
    }

    public async Task<ServiceKitPartDto> CreateServiceKitPartAsync(int serviceKitId, CreateServiceKitPartDto createServiceKitPartDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(serviceKitId);
      ArgumentNullException.ThrowIfNull(createServiceKitPartDto);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(createServiceKitPartDto.PartId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(createServiceKitPartDto.Quantity);

      var serviceKit = await _partRepository.GetServiceKitByIdAsync(serviceKitId);

      if(serviceKit is null)
      {
        throw new KeyNotFoundException($"Service Kit ID: {serviceKitId} was not found.");
      }

      var part = await _partRepository.GetPartByIdAsync(createServiceKitPartDto.PartId);

      if(part is null)
      {
        throw new KeyNotFoundException($"Part ID: {createServiceKitPartDto.PartId} was not found.");
      }

      var servicePart = new ServiceKitPart
      {
        ServiceKitId = serviceKitId,
        PartId = createServiceKitPartDto.PartId,
        Quantity = createServiceKitPartDto.Quantity
      };

      var createdPart = await _partRepository.CreateServiceKitPartAsync(servicePart);

      return _mapper.Map<ServiceKitPartDto>(createdPart);
    }

    public async Task<PartDto?> GetPartByIdAsync(int partId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(partId);

      var part = await _partRepository.GetPartByIdAsync(partId);

      if(part is null)
      {
        return null;
      }

      return _mapper.Map<PartDto>(part);
    }

    public async Task<ServiceKitDto?> GetServiceKitByIdAsync(int serviceKitId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(serviceKitId);

      var kit = await _partRepository.GetServiceKitByIdAsync(serviceKitId);

      if(kit is null)
      {
        return null;
      }

      return _mapper.Map<ServiceKitDto>(kit);
    }

    public async Task<ServiceKitDto?> GetServiceKitByMakeAndModelAsync(string make, string model)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(make);
      ArgumentException.ThrowIfNullOrWhiteSpace(model);

      make = make.Trim().ToUpperInvariant();
      model = model.Trim().ToUpperInvariant();

      var kit = await _partRepository.GetServiceKitByMakeAndModelAsync(make, model);

      if(kit is null)
      {
        return null;
      }

      return _mapper.Map<ServiceKitDto>(kit);
    }

    public async Task<ServiceKitPartDto?> GetServiceKitPartByIdAsync(int serviceKitPartId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(serviceKitPartId);

      var part = await _partRepository.GetServiceKitPartByIdAsync(serviceKitPartId);

      if(part is null)
      {
        return null;
      }

      return _mapper.Map<ServiceKitPartDto>(part);
    }
  }
}