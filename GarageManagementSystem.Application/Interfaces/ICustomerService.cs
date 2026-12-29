using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface ICustomerService
  {
    Task<CustomerDto> AddCustomerAsync(CreateCustomerDto createCustomerDto);

    Task<CustomerDto> UpdateCustomerAsync(int customerId, UpdateCustomerDto updateCustomerDto);

    Task<CustomerDto?> GetCustomerByIdAsync(int customerId);

    Task<PagedResult<CustomerDto>> GetAllCustomersAsync(int page, int pageSize);

    Task<PagedResult<CustomerDto>> SearchCustomersAsync(int page, int pageSize, string searchTerm);
  }
}