using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GarageManagementSystem.Application.Hubs
{
  [Authorize(Roles = "Mechanic")]
  public class MechanicHub : Hub
  {
    public override async Task OnConnectedAsync()
    {
      var mechanicId = Context.User?.FindFirstValue("MechanicId");
      
      if (mechanicId is not null)
      {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Mechanic_{mechanicId}");
      }

      await base.OnConnectedAsync();
    }
  }
}