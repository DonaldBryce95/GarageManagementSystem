using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Infrastructure.Data;
using GarageManagementSystem.Tests.Integration.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace GarageManagementSystem.Tests.Integration
{
  public class CustomerApiIntegrationTests
  {
    [Fact]
    public async Task GetCustomerById_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.GetAsync("api/customers/999");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCustomerById_ReturnsOk_WhenCustomerExists()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.GetAsync("api/customers/1");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();

      customer.ShouldNotBeNull();
      customer.CustomerId.ShouldBe(1);
      customer.FirstName.ShouldBe("John");
      customer.LastName.ShouldBe("Smith");
      customer.Email.ShouldBe("JohnSmith@example.com");
      customer.PhoneNumber.ShouldBe("09887372821");
    }

    [Fact]
    public async Task AddCustomer_ReturnsCreatedAtAction()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      var createCustomerDto = new CreateCustomerDto
      {
        FirstName = "Daisy",
        LastName = "Willis",
        Email = "DaisyWillis@example.com",
        PhoneNumber = "09737373331"
      };

      using var client = factory.CreateClient();
      
      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PostAsJsonAsync("api/customers", createCustomerDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      var createdCustomer = await response.Content.ReadFromJsonAsync<CustomerDto>();

      createdCustomer.ShouldNotBeNull();
      createdCustomer.CustomerId.ShouldBeGreaterThan(0);
      createdCustomer.FirstName.ShouldBe("Daisy");
      createdCustomer.LastName.ShouldBe("Willis");
      createdCustomer.Email.ShouldBe("DaisyWillis@example.com");
      createdCustomer.PhoneNumber.ShouldBe("09737373331");

      response.Headers.Location.ShouldNotBeNull();
      response.Headers.Location.ToString().ShouldContain("api/customers/");
    }

    [Fact]
    public async Task UpdateCustomer_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      var updateCustomerDto = new UpdateCustomerDto
      {
        FirstName = "Daisy",
        LastName = "Willis",
        Email = "DaisyWillis@example.com",
        PhoneNumber = "09737373331"
      };

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PutAsJsonAsync("api/customers/1", updateCustomerDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var updatedCustomer = await response.Content.ReadFromJsonAsync<CustomerDto>();

      updatedCustomer.ShouldNotBeNull();
      updatedCustomer.CustomerId.ShouldBe(1);
      updatedCustomer.FirstName.ShouldBe("Daisy");
      updatedCustomer.LastName.ShouldBe("Willis");
      updatedCustomer.Email.ShouldBe("DaisyWillis@example.com");
      updatedCustomer.PhoneNumber.ShouldBe("09737373331");
    }
  }
}