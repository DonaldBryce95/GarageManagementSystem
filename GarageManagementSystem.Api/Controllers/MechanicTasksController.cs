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
  }
}