using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace GarageManagementSystem.Infrastructure.Services
{
  public class AuthService : IAuthService
  {
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
      _userManager = userManager;
      _configuration = configuration;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
      ArgumentNullException.ThrowIfNull(loginDto);
      ArgumentException.ThrowIfNullOrWhiteSpace(loginDto.Email);
      ArgumentException.ThrowIfNullOrWhiteSpace(loginDto.Password);

      var user = await _userManager.FindByEmailAsync(loginDto.Email);

      if(user is null)
      {
        throw new UnauthorizedAccessException("Invalid email or password.");
      }

      var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);

      if (!result)
      {
        throw new UnauthorizedAccessException("Invalid email or password.");
      }

      if (string.IsNullOrWhiteSpace(user.Email))
      {
        throw new InvalidOperationException("User email is not configured.");
      }

      var roles = await _userManager.GetRolesAsync(user);

      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email)
      };

      if(user.MechanicId.HasValue)
      {
        claims.Add(new Claim("MechanicId", user.MechanicId.Value.ToString()));
      }

      foreach (var role in roles)
      {
        claims.Add(new Claim(ClaimTypes.Role, role));
      }

      var secretKey = _configuration["Jwt:Secret"];

      if (string.IsNullOrEmpty(secretKey))
      {
        throw new InvalidOperationException("JWT secret is not configured.");
      }

      if (Encoding.UTF8.GetByteCount(secretKey) < 32)
      {
        throw new InvalidOperationException("JWT secret must be at least 32 bytes.");
      }

      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

      var credentials = new SigningCredentials(
        key,
        SecurityAlgorithms.HmacSha256
      );

      var issuer = _configuration["Jwt:Issuer"];
      var audience = _configuration["Jwt:Audience"];

      if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
      {
        throw new InvalidOperationException("JWT issuer or audience is not configured.");
      }

      var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(60),
        signingCredentials: credentials
      );

      var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

      return new LoginResponseDto
      {
        Token = tokenString
      };
    }
  }
}