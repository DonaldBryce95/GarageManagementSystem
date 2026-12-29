using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Services
{
  public class MechanicService : IMechanicService
  {
    private readonly IMechanicRepository _mechanicRepository;

    private readonly IMapper _mapper;

    public MechanicService(IMechanicRepository mechanicRepository, IMapper mapper)
    {
      _mechanicRepository = mechanicRepository;
      _mapper = mapper;
    }

    public async Task<MechanicDto> AddMechanicAsync(CreateMechanicDto createMechanicDto)
    {
      ArgumentNullException.ThrowIfNull(createMechanicDto);
      ArgumentException.ThrowIfNullOrWhiteSpace(createMechanicDto.FirstName);
      ArgumentException.ThrowIfNullOrWhiteSpace(createMechanicDto.LastName);

      var mechanic = new Mechanic
      {
        FirstName = createMechanicDto.FirstName,
        LastName = createMechanicDto.LastName
      };

      var createdMechanic = await _mechanicRepository.AddMechanicAsync(mechanic);

      return _mapper.Map<MechanicDto>(createdMechanic);
    }

    public async Task<PagedResult<MechanicDto>> GetAllMechanicsAsync(int page, int pageSize)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
      
      var mechanics = await _mechanicRepository.GetAllMechanicsAsync(page, pageSize);

      return _mapper.Map<PagedResult<MechanicDto>>(mechanics);
    }
  }
}