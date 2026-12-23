using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Dtos
{
  public class MechanicTaskDto
  {
    public int MechanicTaskId { get; set; }

    public int BookingId { get; set; }

    public int MechanicId { get; set; }

    public MechanicTaskStatus Status { get; set; }
  }
}