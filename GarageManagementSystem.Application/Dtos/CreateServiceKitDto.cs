using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Application.Dtos
{
  public class CreateServiceKitDto
  {
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Make { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Model { get; set; } = string.Empty;
  }
}