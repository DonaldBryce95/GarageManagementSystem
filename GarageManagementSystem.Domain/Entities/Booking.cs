namespace GarageManagementSystem.Domain.Entities
{
  public class Booking
  {
    public int BookingId { get; set; }

    public int MechanicId { get; set; }

    public int VehicleId { get; set; }

    public Vehicle Vehicle { get; set; } = null!;

    public Mechanic? Mechanic { get; set; }

    public BookingStatus BookingStatus { get; set; }

    public BookingType BookingType { get; set; }

    public DateTime AppointmentDate { get; set; }

    public TimeSpan Duration => BookingType switch
    {
      BookingType.Service => TimeSpan.FromHours(1),
      BookingType.Repair => TimeSpan.FromHours(2),
      _ => throw new ArgumentOutOfRangeException()
    };

    public DateTime EndDateTime => AppointmentDate + Duration;

    public ICollection<BookingPart> BookingParts { get; set; } = new List<BookingPart>();

    public ICollection<MechanicTask> MechanicTasks { get; set; } = new List<MechanicTask>();
  }
}