namespace GarageManagementSystem.Application.Events
{
  public class MechanicTaskCompletedEvent
  {
    public int MechanicTaskId { get; set; }

    public int BookingId { get; set; }

    public int MechanicId { get; set; }
  }
}