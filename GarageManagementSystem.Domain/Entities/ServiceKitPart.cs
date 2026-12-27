namespace GarageManagementSystem.Domain.Entities
{
  public class ServiceKitPart
  {
    public int ServiceKitPartId { get; set; }

    public int ServiceKitId { get; set; }

    public ServiceKit ServiceKit { get; set; } = null!;

    public int PartId { get; set; }

    public Part Part { get; set; } = null!;

    public int Quantity { get; set; }
  }
}