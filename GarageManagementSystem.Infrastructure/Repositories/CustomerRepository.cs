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

    public async Task<PagedResult<Customer>> GetAllCustomersAsync(int page, int pageSize)
    {
      var totalCount = await _dbContext.Customers.CountAsync();

      var customers = await _dbContext.Customers.OrderBy(c => c.CustomerId).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      var result = new PagedResult<Customer>
      {
        Items = customers,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
      };

      return result;
    }

    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
      return await _dbContext.Customers.Include(c => c.Vehicles).FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task<PagedResult<Customer>> SearchCustomersAsync(int page, int pageSize, string searchTerm)
    {
      var totalCount = await _dbContext.Customers.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm)).CountAsync();

      var customers = await _dbContext.Customers.Where(c => c.FirstName.Contains(searchTerm) || c.LastName.Contains(searchTerm)).OrderBy(c => c.CustomerId).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

      var result = new PagedResult<Customer>
      {
        Items = customers,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount
      };

      return result;
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
      _dbContext.Customers.Update(customer);

      await _dbContext.SaveChangesAsync();

      return customer;
    }
  }
}