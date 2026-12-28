using System.Net.Http.Json;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Infrastructure.Data;
using GarageManagementSystem.Tests.Integration.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using GarageManagementSystem.Domain.Entities;
using Shouldly;
using System.Net.Http.Headers;

namespace GarageManagementSystem.Tests.Integration
{
  public class BookingApiIntegrationTests
  {
    [Fact]
    public async Task GetAllBookings_ReturnsOk()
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

      var response = await client.GetAsync("api/bookings?date=2026-12-21");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var bookings = await response.Content.ReadFromJsonAsync<IEnumerable<BookingDto>>();

      bookings.ShouldNotBeNull();
      bookings.Count().ShouldBe(3);
    }

    [Fact]
    public async Task GetBookingById_ReturnsNotFound_WhenBookingDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.GetAsync("api/bookings/999");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }

    
    [Fact]
    public async Task GetBookingById_ReturnsOk_WhenBookingExists()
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

      var response = await client.GetAsync("api/bookings/1");

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

      var booking = await response.Content.ReadFromJsonAsync<BookingDto>();

      booking.ShouldNotBeNull();
      booking.BookingId.ShouldBe(1);
      booking.MechanicId.ShouldBe(1);
      booking.VehicleId.ShouldBe(1);
      booking.BookingType.ShouldBe(BookingType.Service);
      booking.BookingStatus.ShouldBe(BookingStatus.Pending);
    }

    [Fact]
    public async Task CreateBooking_ReturnCreated_WhenDataIsValid()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await GarageDataSeeder.SeedAsync(db);
      }

      var createBookingDto = new CreateBookingDto
      {
        BookingType = BookingType.Service,
        AppointmentDate = new DateTime(2026, 12, 23, 10, 0, 0),
        ServiceKitId = 1
      };

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PostAsJsonAsync("api/bookings/1/1/1/book", createBookingDto);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      var createdBooking = await response.Content.ReadFromJsonAsync<BookingDto>();

      createdBooking.ShouldNotBeNull();
      createdBooking.BookingId.ShouldBeGreaterThan(0);
      createdBooking.MechanicId.ShouldBe(1);
      createdBooking.VehicleId.ShouldBe(1);
      createdBooking.BookingStatus.ShouldBe(BookingStatus.Confirmed);
      createdBooking.BookingType.ShouldBe(BookingType.Service);
      createdBooking.AppointmentDate.ShouldBe(new DateTime(2026, 12, 23, 10, 0, 0));

      response.Headers.Location.ShouldNotBeNull();
      response.Headers.Location.ToString().ShouldContain("api/bookings/");
    }

    [Fact]
    public async Task SendTask_ReturnsCreatedAndPersistsMechanicTask()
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

      var response = await client.PostAsync("/api/bookings/1/tasks", null);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      var task = await response.Content.ReadFromJsonAsync<MechanicTaskDto>();

      task.ShouldNotBeNull();
      task.BookingId.ShouldBe(1);
      task.MechanicId.ShouldBe(1);
      task.MechanicTaskId.ShouldBeGreaterThan(0);
      task.Status.ShouldBe(MechanicTaskStatus.Pending);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedTask = await db.MechanicTasks.FirstOrDefaultAsync(x => x.BookingId == 1);

        savedTask.ShouldNotBeNull();
        savedTask.BookingId.ShouldBe(1);
        savedTask.MechanicId.ShouldBe(1);
        savedTask.Status.ShouldBe(MechanicTaskStatus.Pending);
      }
    }

    [Fact]
    public async Task SendTask_ReturnsConflict_WhenTaskAlreadyExists()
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

      var response = await client.PostAsync("/api/bookings/1/tasks", null);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Created);

      var task = await response.Content.ReadFromJsonAsync<MechanicTaskDto>();

      task.ShouldNotBeNull();
      task.BookingId.ShouldBe(1);
      task.MechanicId.ShouldBe(1);
      task.MechanicTaskId.ShouldBeGreaterThan(0);
      task.Status.ShouldBe(MechanicTaskStatus.Pending);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedTask = await db.MechanicTasks.FirstOrDefaultAsync(x => x.BookingId == 1);

        savedTask.ShouldNotBeNull();
        savedTask.BookingId.ShouldBe(1);
        savedTask.MechanicId.ShouldBe(1);
        savedTask.Status.ShouldBe(MechanicTaskStatus.Pending);
      }

      var response2 = await client.PostAsync("/api/bookings/1/tasks", null);

      response2.StatusCode.ShouldBe(System.Net.HttpStatusCode.Conflict);

      using (var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedTasks = await db.MechanicTasks.Where(x => x.BookingId == 1).ToListAsync();

        savedTasks.Count.ShouldBe(1);
        savedTasks[0].BookingId.ShouldBe(1);
        savedTasks[0].MechanicId.ShouldBe(1);
        savedTasks[0].Status.ShouldBe(MechanicTaskStatus.Pending);
      }
    }

    [Fact]
    public async Task SendTask_ReturnsNotFound_WhenBookingDoesNotExist()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PostAsync("/api/bookings/999/tasks", null);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);

      using(var scope = factory.Services.CreateScope())
      {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var savedTasks = await db.MechanicTasks.ToListAsync();

        savedTasks.Count.ShouldBe(0);
      }
    }
  }
}