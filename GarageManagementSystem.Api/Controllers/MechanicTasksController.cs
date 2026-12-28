using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Mechanic")]
  public class MechanicTasksController : ControllerBase
  {
    private readonly IMechanicTaskService _mechanicTaskService;

    public MechanicTasksController(IMechanicTaskService mechanicTaskService)
    {
      _mechanicTaskService = mechanicTaskService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MechanicTaskDto>>> GetAllMechanicTasks()
    {
      if (!int.TryParse(User.FindFirst("MechanicId")?.Value, out var mechanicId))
        return Forbid();

      var tasks = await _mechanicTaskService.GetAllMechanicTasksByIdAsync(mechanicId);

      return Ok(tasks);
    }

    [HttpPatch("{taskId}/accept")]
    public async Task<ActionResult<MechanicTaskDto>> AcceptTask(int taskId)
    {
      var mechanic = User.FindFirst("MechanicId");

      if (mechanic is null)
      {
        return Unauthorized();
      }

      if (!int.TryParse(mechanic.Value, out int mechanicId))
      {
        return Unauthorized();
      }

      var task = await _mechanicTaskService.AcceptTaskAsync(mechanicId, taskId);

      return Ok(task);
    }

    [HttpGet("{taskId}/details")]
    public async Task<ActionResult<MechanicTaskDetailsDto>> GetTaskDetails(int taskId)
    {
      var mechanic = User.FindFirst("MechanicId");

      if(mechanic is null)
      {
        return Unauthorized();
      }

      if(!int.TryParse(mechanic.Value, out int mechanicId))
      {
        return Unauthorized();
      }

      var task = await _mechanicTaskService.GetTaskDetailsByTaskIdAsync(taskId, mechanicId);

      if(task is null)
      {
        return NotFound();
      }

      return Ok(task);
    }

    [HttpPatch("{taskId}/complete")]
    public async Task<ActionResult> CompleteTask(int taskId, CompleteTaskDto completeTaskDto)
    {
      var mechanic = User.FindFirst("MechanicId");

      if(mechanic is null)
      {
        return Unauthorized();
      }

      if(!int.TryParse(mechanic.Value, out int mechanicId))
      {
        return Unauthorized();
      }

      await _mechanicTaskService.CompleteTaskAsync(taskId, mechanicId, completeTaskDto);

      return NoContent();
    }
  }
}