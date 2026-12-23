using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GarageManagementSystem.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class BookingsController : ControllerBase
  {
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
      _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings(DateTime date)
    {
      var bookings = await _bookingService.GetBookingsByDateAsync(date);

      return Ok(bookings);
    }

    [HttpGet("weekly")]
    public async Task<ActionResult<IEnumerable<WeeklyBookingDto>>> GetWeeklyBookings(DateTime startDate)
    {
      var bookings = await _bookingService.GetBookingsByWeekAsync(startDate);

      return Ok(bookings);
    }

    [HttpGet("{bookingId}")]
    public async Task<ActionResult<BookingDto>> GetBookingById(int bookingId)
    {
      var booking = await _bookingService.GetBookingByIdAsync(bookingId);

      if(booking is null)
      {
        return NotFound();
      }

      return booking;
    }

    [HttpGet("{vehicleId}/bookings")]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingsByVehicleId(int vehicleId)
    {
      var bookings = await _bookingService.GetBookingsByVehicleIdAsync(vehicleId);

      return Ok(bookings);
    }

    [HttpPost("{customerId}/{vehicleId}/{mechanicId}/book")]
    public async Task<ActionResult<BookingDto>> CreateBooking(int customerId, int vehicleId, int mechanicId, [FromBody] CreateBookingDto createBookingDto)
    {
      var booking = await _bookingService.CreateBookingAsync(customerId, vehicleId, mechanicId, createBookingDto);

      return CreatedAtAction(nameof(GetBookingById), new { bookingId = booking.BookingId}, booking);
    }

    [HttpPost("{bookingId}/tasks")]
    public async Task<ActionResult<MechanicTaskDto>> SendTask(int bookingId)
    {
      var task = await _bookingService.SendMechanicTaskAsync(bookingId);

      return StatusCode(StatusCodes.Status201Created, task);
    }
  }
}