using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;

namespace GarageManagementSystem.Tests.Integration.Helpers
{
  public class GarageDataSeeder
  {
    public static async Task SeedAsync(ApplicationDbContext db)
    {
      db.Mechanics.AddRange(
        new Mechanic { 
          MechanicId = 1, 
          FirstName = "Roger", 
          LastName = "Morphy", 
          PhoneNumber = "09887763533"},
        new Mechanic { 
          MechanicId = 2, 
          FirstName = "Tim", 
          LastName = "Dillon", 
          PhoneNumber = "09873373737"}
      );

      db.Customers.AddRange(
        new Customer { 
          CustomerId = 1, 
          FirstName = "John", 
          LastName = "Smith", 
          Email = "JohnSmith@example.com", 
          PhoneNumber = "09887372821"},
        new Customer { 
          CustomerId = 2, 
          FirstName = "Sarah", 
          LastName = "Collins", 
          Email = "SarahCollins@example.com", PhoneNumber = "09874847383"},
        new Customer { 
          CustomerId = 3, 
          FirstName = "Dave", 
          LastName = "Jones", 
          Email = "DaveJones@example.com", 
          PhoneNumber = "09887653533"}
      );

      db.Vehicles.AddRange(
        new Vehicle { 
          VehicleId = 1, 
          CustomerId = 1, 
          Make = "Honda", 
          Model = "Civic", 
          RegistrationNumber = "LK67HYT"},
        new Vehicle { 
          VehicleId = 2, 
          CustomerId = 2, 
          Make = "BMW", 
          Model = "3 Series", 
          RegistrationNumber = "BP69DAW"},
        new Vehicle { 
          VehicleId = 3, 
          CustomerId = 3, 
          Make = "Toyota", 
          Model = "Corolla", 
          RegistrationNumber = "HY70WRQ"},
        new Vehicle { 
          VehicleId = 4, 
          CustomerId = 1, 
          Make = "Ford", 
          Model = "Focus", 
          RegistrationNumber = "PL69YTU"}
      );

      db.Parts.Add(
        new Part
        {
          PartId = 1,
          ProductName = "Honda Civic Oil Filter",
          ProductNumber = "CIVOF-001",
          StockQuantity = 50
        }
      );

      db.ServiceKits.Add(
        new ServiceKit
        {
          ServiceKitId = 1,
          Make = "HONDA",
          Model = "CIVIC"
        }
      );

      db.ServiceKitParts.Add(
        new ServiceKitPart
        {
          ServiceKitPartId = 1,
          ServiceKitId = 1,
          PartId = 1,
          Quantity = 1
        }
      );

      db.Bookings.AddRange(
        new Booking
        {
          BookingId = 1,
          MechanicId = 1,
          VehicleId = 1,
          BookingType = BookingType.Service,
          BookingStatus = BookingStatus.Pending,
          AppointmentDate = new DateTime(2026, 12, 21, 9, 0, 0)
        },
        new Booking
        {
          BookingId = 2,
          MechanicId = 1,
          VehicleId = 2,
          BookingType = BookingType.Repair,
          BookingStatus = BookingStatus.Confirmed,
          AppointmentDate = new DateTime(2026, 12, 21, 11, 0, 0)
        },
        new Booking
        {
          BookingId = 3,
          MechanicId = 2,
          VehicleId = 3,
          BookingType = BookingType.Repair,
          BookingStatus = BookingStatus.AwaitingRepair,
          AppointmentDate = new DateTime(2026, 12, 21, 9, 0, 0)
        },
        new Booking
        {
          BookingId = 4,
          MechanicId = 2,
          VehicleId = 4,
          BookingType = BookingType.Service,
          BookingStatus = BookingStatus.Pending,
          AppointmentDate = new DateTime(2026, 12, 22, 14, 0, 0)
        },
        new Booking
        {
          BookingId = 5,
          MechanicId = 1,
          VehicleId = 3,
          BookingType = BookingType.Service,
          BookingStatus = BookingStatus.Completed,
          AppointmentDate = new DateTime(2026, 12, 17, 10, 0, 0)
        }
      );

      await db.SaveChangesAsync();
    }
  }
}