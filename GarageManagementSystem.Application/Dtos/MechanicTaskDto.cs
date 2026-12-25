using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Dtos
{
  public class MechanicTaskDto
  {
    public int MechanicTaskId { get; set; }

    public int BookingId { get; set; }

    public BookingStatus BookingStatus { get; set; }

    public BookingType BookingType { get; set; }

    public int MechanicId { get; set; }

    public MechanicTaskStatus Status { get; set; }

    public DateTime AppointmentDate { get; set; }

    public string Registration { get; set; } = string.Empty;

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;
  }
}