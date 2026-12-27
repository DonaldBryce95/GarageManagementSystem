namespace GarageManagementSystem.Domain.Entities
{
  public class ServiceKit
  {
    public int ServiceKitId { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public ICollection<ServiceKitPart> ServiceKitParts { get; set; } = new List<ServiceKitPart>();
  }
}