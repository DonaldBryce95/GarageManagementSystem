namespace GarageManagementSystem.Domain.Entities
{
  public class Booking
  {
    public int BookingId { get; set; }

    public int MechanicId { get; set; }

    public int VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Mechanic? Mechanic { get; set; }

    public BookingStatus BookingStatus { get; set; }

    public BookingType BookingType { get; set; }

    public DateTime AppointmentDate { get; set; }

    public ICollection<BookingPart> BookingParts { get; set; } = new List<BookingPart>();
  }
}