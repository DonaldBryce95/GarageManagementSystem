namespace GarageManagementSystem.Domain.Entities
{
  public class Part
  {
    public int PartId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductNumber { get; set; } = string.Empty;

    public int StockQuantity { get; set; }

    public ICollection<BookingPart> BookingParts { get; set; } = new List<BookingPart>();

    public ICollection<ServiceKitPart> ServiceKitParts { get; set; } = new List<ServiceKitPart>();
  }
}