using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IBookingRepository
  {
    Task<Booking> CreateBookingAsync(Booking booking);

    Task<IEnumerable<Booking>> GetBookingsByDateAsync(DateTime date);

    Task<IEnumerable<Booking>> GetBookingsByVehicleIdAsync(int vehicleId);
    
    Task<IEnumerable<Booking>> GetBookingsByWeekAsync(DateTime startDate);

    Task<bool> HasOverlappingBookingAsync(int mechanicId, DateTime requestedStart, DateTime requestedEnd);

    Task<Booking?> GetBookingByIdAsync(int bookingId);
  }
}