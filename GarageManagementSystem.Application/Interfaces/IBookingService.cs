using GarageManagementSystem.Application.Dtos;

namespace GarageManagementSystem.Application.Interfaces
{
  public interface IBookingService
  {
    Task<IEnumerable<BookingDto>> GetBookingsByDateAsync(DateTime date);

    Task<IEnumerable<WeeklyBookingDto>> GetBookingsByWeekAsync(DateTime startDate);

    Task<BookingDto> CreateBookingAsync(int customerId, int vehicleId, int mechanicId, CreateBookingDto createBookingDto);

    Task<BookingDto?> GetBookingByIdAsync(int bookingId);

    Task<IEnumerable<BookingDto>> GetBookingsByVehicleIdAsync(int vehicleId);

    Task<MechanicTaskDto> SendMechanicTaskAsync(int bookingId);
  }
}