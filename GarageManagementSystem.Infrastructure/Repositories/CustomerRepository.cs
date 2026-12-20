using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class CustomerRepository : ICustomerRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public CustomerRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Customer> AddCustomerAsync(Customer customer)
    {
      await _dbContext.Customers.AddAsync(customer);

      await _dbContext.SaveChangesAsync();

      return customer;
    }

    public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
      return await _dbContext.Customers.ToListAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
      return await _dbContext.Customers.Include(c => c.Vehicles).FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
      _dbContext.Customers.Update(customer);

      await _dbContext.SaveChangesAsync();

      return customer;
    }
  }
}