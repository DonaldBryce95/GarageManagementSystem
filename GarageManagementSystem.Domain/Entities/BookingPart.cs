namespace GarageManagementSystem.Domain.Entities
{
  public class BookingPart
  {
    public int BookingId { get; set; }
    
    public int PartId { get; set; }

    public int Quantity { get; set; }

    public Booking Booking { get; set; } = null!;

    public Part Part { get; set; } = null!;

    public bool Fitted { get; set; }
  }
}