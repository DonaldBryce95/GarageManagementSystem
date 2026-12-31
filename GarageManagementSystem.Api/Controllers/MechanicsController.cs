using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin, Staff")]
  public class MechanicsController : ControllerBase
  {
    private readonly IMechanicService _mechanicService;

    public MechanicsController(IMechanicService mechanicService)
    {
      _mechanicService = mechanicService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MechanicDto>>> GetAllMechanics([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
      var mechanics = await _mechanicService.GetAllMechanicsAsync(page, pageSize);

      return Ok(mechanics);
    }

    [HttpPost]
    public async Task<ActionResult<MechanicDto>> AddMechanic(CreateMechanicDto createMechanicDto)
    {
      var mechanic = await _mechanicService.AddMechanicAsync(createMechanicDto);

      return StatusCode(201, mechanic);
    }
  }
}