using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;

namespace GarageManagementSystem.Application.Services
{
  public class DashboardService : IDashboardService
  {
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
      _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
    {
      var pendingMechanicTasks = await _dashboardRepository.GetPendingMechanicTasksAsync();
      var totalCustomers = await _dashboardRepository.GetTotalCustomersAsync();
      var totalVehicles = await _dashboardRepository.GetTotalVehiclesAsync();
      var upcomingBookings = await _dashboardRepository.GetUpcomingBookingsAsync();

      return new DashboardStatisticsDto
      {
        PendingMechanicTasks = pendingMechanicTasks,
        TotalCustomers = totalCustomers,
        TotalVehicles = totalVehicles,
        UpcomingBookings = upcomingBookings
      };
    }
  }
}