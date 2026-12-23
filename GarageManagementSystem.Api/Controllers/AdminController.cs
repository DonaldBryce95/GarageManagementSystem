using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin")]
  public class AdminController : ControllerBase
  {
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
      _userManager = userManager;
      _roleManager = roleManager;
    }

    [HttpPost("users/{userId}/roles")]
    public async Task<ActionResult> AssignRole(string userId, AssignRoleDto assignRoleDto)
    {
      if (assignRoleDto.Role != "Staff" && assignRoleDto.Role != "Mechanic")
      {
        return BadRequest("Only Staff and Mechanic roles can be assigned.");
      }
      
      var user = await _userManager.FindByIdAsync(userId);

      if(user is null)
      {
        return NotFound();
      }

      var roleExists = await _roleManager.RoleExistsAsync(assignRoleDto.Role);

      if(!roleExists)
      {
        return BadRequest("Role does not exist.");
      }

      var result = await _userManager.AddToRoleAsync(user, assignRoleDto.Role);

      if (!result.Succeeded)
      {
        return BadRequest(result.Errors);
      }

      return NoContent();
    }

    [HttpPost("users")]
    public async Task<ActionResult> CreateUser(CreateUserDto createUserDto)
    {
      var user = await _userManager.FindByEmailAsync(createUserDto.Email);

      if (user is not null)
      {
        return Conflict("User already exists");
      }

      if (createUserDto.Role != "Staff" && createUserDto.Role != "Mechanic")
      {
        return BadRequest("Only Staff and Mechanic accounts can be created.");
      }

      var roleExists = await _roleManager.RoleExistsAsync(createUserDto.Role);

      if (!roleExists)
      {
        return BadRequest("Role does not exist.");
      }

      var newUser = new ApplicationUser
      {
        UserName = createUserDto.Email,
        Email = createUserDto.Email
      };

      var result = await _userManager.CreateAsync(newUser, createUserDto.Password);

      if (!result.Succeeded)
      {
        return BadRequest(result.Errors);
      }

      var roleResult = await _userManager.AddToRoleAsync(newUser, createUserDto.Role);

      if (!roleResult.Succeeded)
      {
        await _userManager.DeleteAsync(newUser);
        return BadRequest(roleResult.Errors);
      }

      return Ok();
    }
  }
}