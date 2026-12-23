using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class AuthController : ControllerBase
  {
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
      _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginAsync(LoginDto loginDto)
    {
      var token = await _authService.LoginAsync(loginDto);

      return Ok(token);
    }
  }
}