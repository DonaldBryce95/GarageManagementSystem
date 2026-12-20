namespace GarageManagementSystem.Application.Dtos
{
  public class VehicleDto
  {
    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string RegistrationNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
  }
}