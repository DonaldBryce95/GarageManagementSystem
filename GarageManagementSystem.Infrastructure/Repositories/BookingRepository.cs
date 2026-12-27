using System.Runtime.InteropServices.Marshalling;
using System.Transactions;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageManagementSystem.Infrastructure.Repositories
{
  public class BookingRepository : IBookingRepository
  {
    private readonly ApplicationDbContext _dbContext;

    public BookingRepository(ApplicationDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
      await using var transaction = await _dbContext.Database.BeginTransactionAsync();
      try
      {
        await _dbContext.Bookings.AddAsync(booking);

        await _dbContext.SaveChangesAsync();

        await transaction.CommitAsync();

        return booking;
      }
      catch
      {
        await transaction.RollbackAsync();
        throw;
      }
    }

    public async Task<Booking?> GetBookingByIdAsync(int bookingId)
    {
      return await _dbContext.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId);
    }

    public async Task<IEnumerable<Booking>> GetBookingsByVehicleIdAsync(int vehicleId)
    {
      return await _dbContext.Bookings
        .Where(b => b.VehicleId == vehicleId)
        .OrderByDescending(b => b.AppointmentDate)
        .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date)
    {
      var startOfDay = date.Date.AddHours(8);
      var endOfDay = date.Date.AddHours(17);

      return await _dbContext.Bookings.Where(b => b.AppointmentDate >= startOfDay && b.AppointmentDate < endOfDay).OrderBy(b => b.AppointmentDate).ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetBookingsByWeekAsync(DateTime startDate)
    {
      var startOfWeek = startDate.Date.AddHours(8);
      var endOfWeek = startDate.Date.AddDays(5).AddHours(8);

      return await _dbContext.Bookings
        .Where(b => b.AppointmentDate >= startOfWeek && 
                    b.AppointmentDate < endOfWeek)
        .Include(b => b.Mechanic)
        .OrderBy(b => b.AppointmentDate)
        .ToListAsync();
    }

    public async Task<bool> HasOverlappingBookingAsync(int mechanicId, DateTime requestedStart, DateTime requestedEnd)
    {
      return await _dbContext.Bookings.AnyAsync(b => b.MechanicId == mechanicId && b.AppointmentDate < requestedEnd && (b.BookingType == BookingType.Service ? b.AppointmentDate.AddHours(1) : b.AppointmentDate.AddHours(2)) > requestedStart);
    }
  }
}