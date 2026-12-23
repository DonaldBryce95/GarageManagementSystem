using GarageManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace GarageManagementSystem.Tests.Integration
{
  public class CustomWebApplicationFactory : WebApplicationFactory<Program>
  {
    private readonly SqliteConnection _dbConnection;

    public CustomWebApplicationFactory()
    {
      _dbConnection = new SqliteConnection("Data Source=:memory:");
      _dbConnection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      builder.UseEnvironment("Testing");

      builder.UseSetting("RabbitMQ:Host", "localhost");
      builder.UseSetting("RabbitMQ:Port", "5673");
      builder.UseSetting("RabbitMQ:Username", "garageapp");
      builder.UseSetting("RabbitMQ:Password", "test-password");

      builder.ConfigureServices(services =>
      {
        services.RemoveAll<ApplicationDbContext>();
        services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
          options.UseSqlite(_dbConnection);
        });
      });

      builder.ConfigureLogging(logging =>
      {
        logging.ClearProviders();
      });
    }

    protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);

      if (disposing)
      {
        _dbConnection.Dispose();
      }
    }

    public async Task InitializeDatabase()
    {
      using var scope = Services.CreateScope();

      var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

      await db.Database.EnsureCreatedAsync();
    }
  }
}