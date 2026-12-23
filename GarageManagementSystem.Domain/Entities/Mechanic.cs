namespace GarageManagementSystem.Domain.Entities
{
  public class Mechanic
  {
    public int MechanicId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public ICollection<MechanicTask> MechanicTasks { get; set; } = new List<MechanicTask>();
  }
}