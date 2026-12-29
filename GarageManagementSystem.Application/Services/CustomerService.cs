using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Services
{
  public class CustomerService : ICustomerService
  {
    private readonly ICustomerRepository _customerRepository;

    private readonly IMapper _mapper;

    public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
    {
      _customerRepository = customerRepository;
      _mapper = mapper;
    }

    public async Task<CustomerDto> AddCustomerAsync(CreateCustomerDto createCustomerDto)
    {
      ArgumentNullException.ThrowIfNull(createCustomerDto);

      var customer = new Customer
      {
        FirstName = createCustomerDto.FirstName,
        LastName = createCustomerDto.LastName,
        Email = createCustomerDto.Email,
        PhoneNumber = createCustomerDto.PhoneNumber
      };

      var newCustomer = await _customerRepository.AddCustomerAsync(customer);

      return _mapper.Map<CustomerDto>(newCustomer);
    }

    public async Task<PagedResult<CustomerDto>> GetAllCustomersAsync(int page, int pageSize)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

      var customers = await _customerRepository.GetAllCustomersAsync(page, pageSize);

      return _mapper.Map<PagedResult<CustomerDto>>(customers);
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int customerId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);

      var customer = await _customerRepository.GetCustomerByIdAsync(customerId);

      if(customer is null)
      {
        return null;
      }

      return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<PagedResult<CustomerDto>> SearchCustomersAsync(int page, int pageSize, string searchTerm)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
      ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);

      var customers = await _customerRepository.SearchCustomersAsync(page, pageSize, searchTerm);

      return _mapper.Map<PagedResult<CustomerDto>>(customers);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(int customerId, UpdateCustomerDto updateCustomerDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
      ArgumentNullException.ThrowIfNull(updateCustomerDto);

      var existingCustomer = await _customerRepository.GetCustomerByIdAsync(customerId);

      if(existingCustomer is null)
      {
        throw new KeyNotFoundException($"Customer with CustomerID: {customerId} was not found.");
      }

      existingCustomer.FirstName = updateCustomerDto.FirstName;
      existingCustomer.LastName = updateCustomerDto.LastName;
      existingCustomer.Email = updateCustomerDto.Email;
      existingCustomer.PhoneNumber = updateCustomerDto.PhoneNumber;

      var updatedCustomer = await _customerRepository.UpdateCustomerAsync(existingCustomer);

      return _mapper.Map<CustomerDto>(updatedCustomer);
    }
  }
}