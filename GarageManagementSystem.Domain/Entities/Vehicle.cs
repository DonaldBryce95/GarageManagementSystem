namespace GarageManagementSystem.Domain.Entities
{
  public class Vehicle
  {
    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string RegistrationNumber { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
  }
}