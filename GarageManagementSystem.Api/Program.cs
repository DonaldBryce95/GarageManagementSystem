using GarageManagementSystem.Api.Exceptions;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Application.Mappings;
using GarageManagementSystem.Application.Services;
using GarageManagementSystem.Infrastructure.Data;
using GarageManagementSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<IMechanicRepository, MechanicRepository>();
builder.Services.AddScoped<IMechanicService, MechanicService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAutoMapper(cfg => { }, typeof(CustomerProfile));

builder.Services.AddCors(options =>
{
options.AddPolicy("React", policy =>
policy.WithOrigins("http://localhost:5174")
.AllowAnyHeader()
.AllowAnyMethod()
.AllowCredentials());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.UseCors("React");

app.MapControllers();

app.Run();

public partial class Program { }