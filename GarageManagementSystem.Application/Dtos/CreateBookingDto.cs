using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Dtos
{
  public class CreateBookingDto
  {
    public BookingType BookingType { get; set; }

    public DateTime AppointmentDate { get; set; }

    public int? ServiceKitId { get; set; }
  }
}