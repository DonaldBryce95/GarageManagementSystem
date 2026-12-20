namespace GarageManagementSystem.Application.Dtos
{
  public class CustomerDto
  {
    public int CustomerId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public List<VehicleDto> Vehicles { get; set; } = [];
  }
}