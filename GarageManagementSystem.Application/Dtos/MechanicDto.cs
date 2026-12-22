namespace GarageManagementSystem.Application.Dtos
{
  public class MechanicDto
  {
    public int MechanicId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    
    public string LastName { get; set; } = string.Empty;

    public List<BookingDto> Bookings { get; set; } = [];
  }
}