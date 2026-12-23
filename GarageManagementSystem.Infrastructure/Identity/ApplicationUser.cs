using Microsoft.AspNetCore.Identity;

namespace GarageManagementSystem.Infrastructure.Identity
{
  public class ApplicationUser : IdentityUser
  {
    public int? MechanicId { get; set; }
  }
}