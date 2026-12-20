using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Dtos
{
  public class WeeklyBookingDto
  {
    public int BookingId { get; set; }

    public int MechanicId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTime AppointmentDate { get; set; }

    public DateTime EndDateTime { get; set; }

    public BookingType BookingType { get; set; }

    public BookingStatus BookingStatus { get; set; }
  }
}