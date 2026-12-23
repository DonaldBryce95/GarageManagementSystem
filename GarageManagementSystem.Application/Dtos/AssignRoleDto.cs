using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Application.Dtos
{
  public class AssignRoleDto
  {
    [Required]
    public string Role { get; set; } = string.Empty;
  }
}