using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Application.Dtos
{
  public class CreateServiceKitPartDto
  {
    [Required]
    [Range(1, int.MaxValue)]
    public int PartId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
  }
}