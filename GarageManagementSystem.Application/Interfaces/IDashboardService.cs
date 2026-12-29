using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IDashboardService
  {
    Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
  }
}