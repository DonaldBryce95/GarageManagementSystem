using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface ICustomerService
  {
    Task<CustomerDto> AddCustomerAsync(CreateCustomerDto createCustomerDto);

    Task<CustomerDto> UpdateCustomerAsync(int customerId, UpdateCustomerDto updateCustomerDto);

    Task<CustomerDto?> GetCustomerByIdAsync(int customerId);

    Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
  }
}