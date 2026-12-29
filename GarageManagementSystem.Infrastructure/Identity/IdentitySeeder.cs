using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace GarageManagementSystem.Infrastructure.Identity
{
  public class IdentitySeeder
  {
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IConfiguration _configuration;

    public IdentitySeeder(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
    {
      _userManager = userManager;
      _roleManager = roleManager;
      _configuration = configuration;
    }

    public async Task SeedAsync()
    {
      var roles = new[] { "Admin", "Staff", "Mechanic" };

      foreach(var role in roles)
      {
        var roleExists = await _roleManager.RoleExistsAsync(role);

        if(!roleExists)
        {
          var result = await _roleManager.CreateAsync(new IdentityRole(role));

          if (!result.Succeeded)
          {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create role {role}: {errors}");
          }
        }
      }

      var adminEmail = _configuration["Admin:Email"];
      var adminPassword = _configuration["Admin:Password"];

      if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
      {
        throw new InvalidOperationException("Admin email or password is not configured.");
      }

      adminEmail = adminEmail.Trim();

      var adminUser = await _userManager.FindByEmailAsync(adminEmail);

      if (adminUser is null)
      {
        adminUser = new ApplicationUser
        {
          UserName = adminEmail,
          Email = adminEmail,
          EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(adminUser, adminPassword);

        if (!result.Succeeded)
        {
          var errors = string.Join("; ", result.Errors.Select(e => e.Description));
          throw new InvalidOperationException($"Failed to create admin user: {errors}");
        }
      }

      var isAdmin = await _userManager.IsInRoleAsync(adminUser, "Admin");

      if (!isAdmin)
      {
        var result = await _userManager.AddToRoleAsync(adminUser, "Admin");

        if (!result.Succeeded)
        {
          var errors = string.Join("; ", result.Errors.Select(e => e.Description));
          throw new InvalidOperationException($"Failed to assign Admin role: {errors}");
        }
      }
    }
  }
}