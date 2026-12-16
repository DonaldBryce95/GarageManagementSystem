using System.ComponentModel.DataAnnotations;

namespace GarageManagementSystem.Application.Dtos
{
  public class UpdateCustomerDto
  {
    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(30, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [StringLength(20, MinimumLength = 5)]
    public string PhoneNumber { get; set; } = string.Empty;
  }
}