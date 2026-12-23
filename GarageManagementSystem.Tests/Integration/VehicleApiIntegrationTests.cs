using System.Net.Http.Headers;
using System.Net.Http.Json;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Infrastructure.Data;
using GarageManagementSystem.Tests.Integration.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace GarageManagementSystem.Tests.Integration
{
  public class VehicleApiIntegratonTests
  {
    [Fact]
    public async Task GetVehicleById_ReturnsNotFound_WhenVehicleDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.GetAsync("api/vehicles/999");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetVehicleById_ReturnsOk_WhenVehicleExists()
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

      var response = await client.GetAsync("api/vehicles/1");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var vehicle = await response.Content.ReadFromJsonAsync<VehicleDto>();

      vehicle.ShouldNotBeNull();
      vehicle.VehicleId.ShouldBe(1);
      vehicle.CustomerId.ShouldBe(1);
      vehicle.Make.ShouldBe("Honda");
      vehicle.Model.ShouldBe("Civic");
      vehicle.RegistrationNumber.ShouldBe("LK67HYT");
    }

    [Fact]
    public async Task AddVehicle_ReturnsCreatedAtAction()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      var createVehicleDto = new CreateVehicleDto
      {
        Make = "Mercedes",
        Model = "C-Class",
        RegistrationNumber = "YT71UTY"
      };

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PostAsJsonAsync("api/vehicles/1/vehicles", createVehicleDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      var createdVehicle = await response.Content.ReadFromJsonAsync<VehicleDto>();

      createdVehicle.ShouldNotBeNull();
      createdVehicle.CustomerId.ShouldBe(1);
      createdVehicle.VehicleId.ShouldBeGreaterThan(0);
      createdVehicle.Make.ShouldBe("Mercedes");
      createdVehicle.Model.ShouldBe("C-Class");
      createdVehicle.RegistrationNumber.ShouldBe("YT71UTY");

      response.Headers.Location.ShouldNotBeNull();
      response.Headers.Location.ToString().ShouldContain("api/Vehicles/");
    }

    [Fact]
    public async Task UpdateVehicle_ReturnsOk()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      var updateVehicleDto = new UpdateVehicleDto
      {
        Make = "Mercedes",
        Model = "C-Class",
        RegistrationNumber = "YT71UTY"
      };

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PutAsJsonAsync("api/vehicles/1", updateVehicleDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var updatedVehicle = await response.Content.ReadFromJsonAsync<VehicleDto>();

      updatedVehicle.ShouldNotBeNull();
      updatedVehicle.VehicleId.ShouldBe(1);
      updatedVehicle.Make.ShouldBe("Mercedes");
      updatedVehicle.Model.ShouldBe("C-Class");
      updatedVehicle.RegistrationNumber.ShouldBe("YT71UTY");
    }
  }
}