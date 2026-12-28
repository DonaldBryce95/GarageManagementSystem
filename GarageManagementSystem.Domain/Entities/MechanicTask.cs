namespace GarageManagementSystem.Domain.Entities
{
  public class MechanicTask
  {
    public int MechanicTaskId { get; set; }

    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public int MechanicId { get; set; }
    
    public Mechanic? Mechanic { get; set; }

    public MechanicTaskStatus Status { get; set; }
  }
}