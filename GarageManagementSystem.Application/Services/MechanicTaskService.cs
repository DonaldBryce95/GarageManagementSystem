using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;

namespace GarageManagementSystem.Application.Services
{
  public class MechanicTaskService : IMechanicTaskService
  {
    private readonly IMechanicTaskRepository _mechanicTaskRepository;

    private readonly IMapper _mapper;

    public MechanicTaskService(IMechanicTaskRepository mechanicTaskRepository, IMapper mapper)
    {
      _mechanicTaskRepository = mechanicTaskRepository;
      _mapper = mapper;
    }

    public async Task<IEnumerable<MechanicTaskDto>> GetAllMechanicTasksByIdAsync(int mechanicId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);

      var tasks = await _mechanicTaskRepository.GetAllMechanicTasksByIdAsync(mechanicId);

      return _mapper.Map<IEnumerable<MechanicTaskDto>>(tasks);
    }
  }
}