using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin, Staff")]
  public class PartsController : ControllerBase
  {
    private readonly IPartService _partService;

    public PartsController(IPartService partService)
    {
      _partService = partService;
    }

    [HttpGet("{partId}")]
    public async Task<ActionResult<PartDto>> GetPartById(int partId)
    {
      var part = await _partService.GetPartByIdAsync(partId);

      if(part is null)
      {
        return NotFound();
      }

      return Ok(part);
    }

    [HttpPost]
    public async Task<ActionResult<PartDto>> CreatePart(CreatePartDto createPartDto)
    {
      var part = await _partService.CreatePartAsync(createPartDto);

      return CreatedAtAction(nameof(GetPartById), new {partId = part.PartId}, part);
    }

    [HttpGet("service-kit/{serviceKitId}")]
    public async Task<ActionResult<ServiceKitDto>> GetServiceKitById(int serviceKitId)
    {
      var kit = await _partService.GetServiceKitByIdAsync(serviceKitId);

      if(kit is null)
      {
        return NotFound();
      }

      return Ok(kit);
    }

    [HttpPost("service-kit")]
    public async Task<ActionResult<ServiceKitDto>> CreateServiceKit(CreateServiceKitDto createServiceKitDto)
    {
      var kit = await _partService.CreateServiceKitAsync(createServiceKitDto);

      return CreatedAtAction(nameof(GetServiceKitById), new {serviceKitId = kit.ServiceKitId}, kit);
    }

    [HttpGet("service-kit-part/{serviceKitPartId}")]
    public async Task<ActionResult<ServiceKitPartDto>> GetServiceKitPartById(int serviceKitPartId)
    {
      var part = await _partService.GetServiceKitPartByIdAsync(serviceKitPartId);

      if(part is null)
      {
        return NotFound();
      }

      return Ok(part);
    }

    [HttpPost("service-kit/{serviceKitId}/parts")]
    public async Task<ActionResult<ServiceKitPartDto>> CreateServiceKitPart(int serviceKitId, CreateServiceKitPartDto createServiceKitPartDto)
    {
      var part = await _partService.CreateServiceKitPartAsync(serviceKitId, createServiceKitPartDto);

      return CreatedAtAction(nameof(GetServiceKitPartById), new {serviceKitPartId = part.ServiceKitPartId}, part);
    }

    [HttpGet("service-kit/{make}/{model}")]
    public async Task<ActionResult<ServiceKitDto>> GetServiceKitByMakeAndModel(string make, string model)
    {
      var kit = await _partService.GetServiceKitByMakeAndModelAsync(make, model);

      if(kit is null)
      {
        return NotFound();
      }

      return Ok(kit);
    }
  }
}