using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin, Staff")]
  public class DashboardController : ControllerBase
  {
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
      _dashboardService = dashboardService;
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<DashboardStatisticsDto>> GetDashboardStatistics()
    {
      var statistics = await _dashboardService.GetDashboardStatisticsAsync();

      return Ok(statistics);
    }
  }
}