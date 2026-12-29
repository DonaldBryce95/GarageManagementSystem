using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class VehiclesController : ControllerBase
  {
    private readonly IVehicleService _vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
      _vehicleService = vehicleService;
    }

    [Authorize(Roles = "Admin, Staff, Mechanic")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleDto>>> GetAllVehicles()
    {
      var vehicles = await _vehicleService.GetAllVehiclesAsync();

      return Ok(vehicles);
    }

    [Authorize(Roles = "Admin, Staff, Mechanic")]
    [HttpGet("{vehicleId}")]
    public async Task<ActionResult<VehicleDto>> GetVehicleById(int vehicleId)
    {
      var vehicle = await _vehicleService.GetVehicleByIdAsync(vehicleId);

      if(vehicle is null)
      {
        return NotFound();
      }

      return Ok(vehicle);
    }

    [Authorize(Roles = "Admin, Staff")]
    [HttpPost("{customerId}/vehicles")]
    public async Task<ActionResult<VehicleDto>> AddVehicle(int customerId, CreateVehicleDto createVehicleDto)
    {
      var vehicle = await _vehicleService.AddVehicleAsync(customerId, createVehicleDto);

      return CreatedAtAction(nameof(GetVehicleById), new { vehicleId = vehicle.VehicleId}, vehicle);
    }

    [Authorize(Roles = "Admin, Staff")]
    [HttpPut("{vehicleId}")]
    public async Task<ActionResult<VehicleDto>> UpdateVehicle(int vehicleId, UpdateVehicleDto updateVehicleDto)
    {
      var vehicle = await _vehicleService.UpdateVehicleAsync(vehicleId, updateVehicleDto);

      return Ok(vehicle);
    }
  }
}