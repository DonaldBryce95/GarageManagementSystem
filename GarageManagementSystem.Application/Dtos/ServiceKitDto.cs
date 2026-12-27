namespace GarageManagementSystem.Application.Dtos
{
  public class ServiceKitDto
  {
    public int ServiceKitId { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;
    
    public ICollection<ServiceKitPartDto> ServiceKitParts { get; set; } = new List<ServiceKitPartDto>();
  }
}