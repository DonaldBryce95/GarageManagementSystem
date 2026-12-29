using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Services
{
  public class VehicleService : IVehicleService
  {
    private readonly IVehicleRepository _vehicleRepository;

    private readonly ICustomerRepository _customerRepository;

    private readonly IMapper _mapper;

    public VehicleService(IVehicleRepository vehicleRepository, ICustomerRepository customerRepository, IMapper mapper)
    {
      _vehicleRepository = vehicleRepository;
      _customerRepository = customerRepository;
      _mapper = mapper;
    }

    public async Task<VehicleDto> AddVehicleAsync(int customerId, CreateVehicleDto createVehicleDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
      ArgumentNullException.ThrowIfNull(createVehicleDto);

      var customer = await _customerRepository.GetCustomerByIdAsync(customerId);

      if(customer is null)
      {
        throw new KeyNotFoundException($"CustomerID: {customerId} was not found.");
      }

      var vehicle = new Vehicle
      {
        CustomerId = customer.CustomerId,
        Make = createVehicleDto.Make,
        Model = createVehicleDto.Model,
        RegistrationNumber = createVehicleDto.RegistrationNumber
      };

      var addedVehicle = await _vehicleRepository.AddVehicleAsync(vehicle);

      return _mapper.Map<VehicleDto>(addedVehicle);
    }

    public async Task<PagedResult<VehicleDto>> GetAllVehiclesAsync(int page, int pageSize)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
      
      var vehicles = await _vehicleRepository.GetAllVehiclesAsync(page, pageSize);

      return _mapper.Map<PagedResult<VehicleDto>>(vehicles);
    }

    public async Task<VehicleDto?> GetVehicleByIdAsync(int vehicleId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehicleId);
      
      var vehicle = await _vehicleRepository.GetVehicleByIdAsync(vehicleId);

      if(vehicle is null)
      {
        return null;
      }

      return _mapper.Map<VehicleDto>(vehicle);
    }

    public async Task<PagedResult<VehicleDto>> SearchVehiclesAsync(int page, int pageSize, string searchTerm)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
      ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);

      var vehicles = await _vehicleRepository.SearchVehiclesAsync(page, pageSize, searchTerm);

      return _mapper.Map<PagedResult<VehicleDto>>(vehicles);
    }

    public async Task<VehicleDto> UpdateVehicleAsync(int vehicleId, UpdateVehicleDto updateVehicleDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehicleId);
      ArgumentNullException.ThrowIfNull(updateVehicleDto);

      var existingVehicle = await _vehicleRepository.GetVehicleByIdAsync(vehicleId);

      if(existingVehicle is null)
      {
        throw new KeyNotFoundException($"Vehicle with VehicleID {vehicleId} was not found.");
      }

      existingVehicle.Make = updateVehicleDto.Make;
      existingVehicle.Model = updateVehicleDto.Model;
      existingVehicle.RegistrationNumber = updateVehicleDto.RegistrationNumber;

      var updatedVehicle = await _vehicleRepository.UpdateVehicleAsync(existingVehicle);

      return _mapper.Map<VehicleDto>(updatedVehicle);
    }
  }
}