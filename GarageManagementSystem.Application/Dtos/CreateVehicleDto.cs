using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Application.Dtos
{
  public class CreateVehicleDto
  {
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Make { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [StringLength(15, MinimumLength = 1)]
    public string RegistrationNumber { get; set; } = string.Empty;
  }
}