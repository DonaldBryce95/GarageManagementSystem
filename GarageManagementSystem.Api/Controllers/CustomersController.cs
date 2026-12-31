using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  [Authorize(Roles = "Admin, Staff")]
  public class CustomersController : ControllerBase
  {
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
      _customerService = customerService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerDto>>> GetAllCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 9)
    {
      var customers = await _customerService.GetAllCustomersAsync(page, pageSize);

      return Ok(customers);
    }

    [HttpGet("{customerId}")]
    public async Task<ActionResult<CustomerDto>> GetCustomerById(int customerId)
    {
      var customer = await _customerService.GetCustomerByIdAsync(customerId);

      if(customer is null)
      {
        return NotFound();
      }

      return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> AddCustomer(CreateCustomerDto createCustomerDto)
    {
      var customer = await _customerService.AddCustomerAsync(createCustomerDto);

      return CreatedAtAction(nameof(GetCustomerById), new { customerId = customer.CustomerId}, customer);
    }

    [HttpPut("{customerId}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(int customerId, UpdateCustomerDto updateCustomerDto)
    {
      var customer = await _customerService.UpdateCustomerAsync(customerId, updateCustomerDto);

      return Ok(customer);
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResult<CustomerDto>>> SearchCustomer([FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string searchTerm)
    {
      var customers = await _customerService.SearchCustomersAsync(page, pageSize, searchTerm);

      return Ok(customers);
    }
  }
}