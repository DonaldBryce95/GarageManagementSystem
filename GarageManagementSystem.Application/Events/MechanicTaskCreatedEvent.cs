namespace GarageManagementSystem.Application.Events
{
  public class MechanicTaskCreatedEvent
  {
    public int MechanicTaskId { get; set; }

    public int BookingId { get; set; }

    public int MechanicId { get; set; }
  }
}