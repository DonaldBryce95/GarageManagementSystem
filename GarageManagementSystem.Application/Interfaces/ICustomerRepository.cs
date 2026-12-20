using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface ICustomerRepository
  {
    Task<Customer> AddCustomerAsync(Customer customer);

    Task<Customer> UpdateCustomerAsync(Customer customer);

    Task<Customer?> GetCustomerByIdAsync(int customerId);

    Task<IEnumerable<Customer>> GetAllCustomersAsync();
  }
}