using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Dtos
{
  public class BookingDto
  {
    public int BookingId { get; set; }

    public int MechanicId { get; set; }

    public int VehicleId { get; set; }

    public BookingStatus BookingStatus { get; set; }

    public BookingType BookingType { get; set; }

    public DateTime AppointmentDate { get; set; }

    public MechanicTaskStatus? MechanicTaskStatus { get; set; }

    public TimeSpan Duration => BookingType switch
    {
      BookingType.Service => TimeSpan.FromHours(1),
      BookingType.Repair => TimeSpan.FromHours(2),
      _ => throw new ArgumentOutOfRangeException()
    };

    public DateTime EndDateTime => AppointmentDate + Duration;
  }
}