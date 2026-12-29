namespace GarageManagementSystem.Application.Interfaces
{
  public interface IDashboardRepository
  {
    Task<int> GetTotalCustomersAsync();

    Task<int> GetTotalVehiclesAsync();

    Task<int> GetUpcomingBookingsAsync();

    Task<int> GetPendingMechanicTasksAsync();
  }
}