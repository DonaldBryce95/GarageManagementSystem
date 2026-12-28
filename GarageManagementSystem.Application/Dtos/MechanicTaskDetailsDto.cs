namespace GarageManagementSystem.Application.Dtos
{
  public class MechanicTaskDetailsDto
  {
    public string RegistrationNumber { get; set; } = string.Empty;

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public ICollection<ServiceKitPartDto> BookingParts { get; set; } = new List<ServiceKitPartDto>();
  }
}