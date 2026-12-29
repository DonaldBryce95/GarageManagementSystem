using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface ICustomerRepository
  {
    Task<Customer> AddCustomerAsync(Customer customer);

    Task<Customer> UpdateCustomerAsync(Customer customer);

    Task<Customer?> GetCustomerByIdAsync(int customerId);

    Task<PagedResult<Customer>> GetAllCustomersAsync(int page, int pageSize);

    Task<PagedResult<Customer>> SearchCustomersAsync(int page, int pageSize, string searchTerm);
  }
}