namespace GarageManagementSystem.Application.Dtos
{
  public class ServiceKitPartDto
  {
    public int ServiceKitPartId { get; set; }

    public int ServiceKitId { get; set; }

    public int PartId { get; set; }

    public int Quantity { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductNumber { get; set; } = string.Empty;

  }
}