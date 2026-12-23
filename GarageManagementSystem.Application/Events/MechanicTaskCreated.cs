namespace GarageManagementSystem.Application.Events
{
  public record MechanicTaskCreated(int MechanicTaskId, int BookingId, int MechanicId);
}