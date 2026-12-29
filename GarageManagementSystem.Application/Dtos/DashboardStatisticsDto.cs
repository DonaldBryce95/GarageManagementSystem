namespace GarageManagementSystem.Application.Dtos
{
  public class DashboardStatisticsDto
  {
    public int TotalCustomers { get; set; }

    public int TotalVehicles { get; set; }

    public int UpcomingBookings { get; set; }

    public int PendingMechanicTasks { get; set; }
  }
}