using System.Text.Json;
using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Events;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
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

    public async Task<MechanicTaskDto> AcceptTaskAsync(int mechanicId, int taskId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(taskId);

      var task = await _mechanicTaskRepository.GetTaskByTaskIdAsync(taskId);

      if(task is null)
      {
        throw new KeyNotFoundException("Task ID not found.");
      }

      if(task.MechanicId != mechanicId)
      {
        throw new UnauthorizedAccessException();
      }

      if(task.Status != MechanicTaskStatus.Pending)
      {
        throw new InvalidOperationException("Task must be pending to accept.");
      }

      task.Status = MechanicTaskStatus.Accepted;

      await _mechanicTaskRepository.SaveAsync(task);

      return _mapper.Map<MechanicTaskDto>(task);
    }

    public async Task CompleteTaskAsync(int taskId, int mechanicId, CompleteTaskDto completeTaskDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(taskId);
      ArgumentNullException.ThrowIfNull(completeTaskDto);
      ArgumentNullException.ThrowIfNull(completeTaskDto.FittedPartIds);

      var task = await _mechanicTaskRepository.GetTaskDetailsByTaskIdAsync(taskId);

      if(task is null)
      {
        throw new KeyNotFoundException("Task ID not found.");
      }

      if(task.MechanicId != mechanicId)
      {
        throw new UnauthorizedAccessException();
      }

      if(completeTaskDto.FittedPartIds.Count == 0)
      {
        throw new ArgumentException("At least one fitted part must be submitted.");
      }

      if(task.Status != MechanicTaskStatus.Accepted)
      {
        throw new InvalidOperationException("Unable to complete task that is not accepted.");
      }

      if(completeTaskDto.FittedPartIds.Count != completeTaskDto.FittedPartIds.Distinct().Count())
      {
        throw new ArgumentException("Duplicate part IDs were submitted.");
      }

      foreach(var part in completeTaskDto.FittedPartIds)
      {
        if(!task.Booking.BookingParts.Any(bp => bp.PartId == part))
        {
          throw new ArgumentException("Submitted parts were not found on the booking.");
        }
      }

      if(task.Booking.BookingParts.Any(bp => !completeTaskDto.FittedPartIds.Contains(bp.PartId)))
      {
        throw new InvalidOperationException("Not all booking parts have been marked as fitted.");
      }

      foreach(var part in task.Booking.BookingParts)
      {
        part.Fitted = true;
      }

      task.Status = MechanicTaskStatus.Completed;
      task.Booking.BookingStatus = BookingStatus.Completed;

      var taskCompletedEvent = new MechanicTaskCompletedEvent
      {
        MechanicTaskId = task.MechanicTaskId,
        MechanicId = task.MechanicId,
        BookingId = task.Booking.BookingId
      };

      var outboxMessage = new OutboxMessage
      {
        Id = Guid.NewGuid(),
        Type = nameof(MechanicTaskCompletedEvent),
        Content = JsonSerializer.Serialize(taskCompletedEvent),
        CreatedAt = DateTime.UtcNow
      };

      await _mechanicTaskRepository.SaveAsync(task, outboxMessage);
    }

    public async Task<IEnumerable<MechanicTaskDto>> GetAllMechanicTasksByIdAsync(int mechanicId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);

      var tasks = await _mechanicTaskRepository.GetAllMechanicTasksByIdAsync(mechanicId);

      return _mapper.Map<IEnumerable<MechanicTaskDto>>(tasks);
    }

    public async Task<MechanicTaskDetailsDto?> GetTaskDetailsByTaskIdAsync(int taskId, int mechanicId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(taskId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);

      var task = await _mechanicTaskRepository.GetTaskDetailsByTaskIdAsync(taskId);

      if(task is null)
      {
        return null;
      }

      if(task.MechanicId != mechanicId)
      {
        throw new UnauthorizedAccessException();
      }

      var taskDto = new MechanicTaskDetailsDto
      {
        RegistrationNumber = task.Booking.Vehicle!.RegistrationNumber,
        Make = task.Booking.Vehicle.Make,
        Model = task.Booking.Vehicle.Model,
        BookingParts = _mapper.Map<List<ServiceKitPartDto>>(task.Booking.BookingParts)
      };

      return taskDto;
    }
  }
}