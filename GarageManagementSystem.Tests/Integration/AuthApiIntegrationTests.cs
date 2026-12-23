using System.Net.Http.Headers;
using Shouldly;

namespace GarageManagementSystem.Tests.Integration
{
  public class AuthApiIntegrationTests
  {
    [Fact]
    public async Task CreateUser_ReturnsUnauthorised_WhenUserIsNotAuthenticated()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var response = await client.PostAsync("/api/admin/users", null);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateUser_ReturnsForbidden_WhenUserDoesNotHaveAdminRole()
    {
      using var factory = new CustomWebApplicationFactory();

      await factory.InitializeDatabase();

      using var client = factory.CreateClient();

      var token = factory.GenerateJwtToken("Staff");

      client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

      var response = await client.PostAsync("/api/admin/users", null);

      response.StatusCode.ShouldBe(System.Net.HttpStatusCode.Forbidden);
    }
  }
}