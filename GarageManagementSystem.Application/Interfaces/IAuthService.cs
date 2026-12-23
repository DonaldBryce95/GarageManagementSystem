using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IAuthService
  {
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
  }
}