using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GarageManagementSystem.Application.Hubs
{
  [Authorize(Roles = "Staff,Admin")]
  public class StaffHub : Hub
  {
    
  }
}