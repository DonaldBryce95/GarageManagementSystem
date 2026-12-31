using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Domain.Entities;
using GarageManagementSystem.Application.Events;
using System.Text.Json;

namespace GarageManagementSystem.Application.Services
{
  public class BookingService : IBookingService
  {
    private readonly IBookingRepository _bookingRepository;

    private readonly ICustomerRepository _customerRepository;

    private readonly IVehicleRepository _vehicleRepository;

    private readonly IMechanicRepository _mechanicRepository;

    private readonly IMechanicTaskRepository _mechanicTaskRepository;

    private readonly IPartRepository _partRepository;

    private readonly IMapper _mapper;

    public BookingService(IBookingRepository bookingRepository, ICustomerRepository customerRepository, IVehicleRepository vehicleRepository, IMechanicRepository mechanicRepository, IMechanicTaskRepository mechanicTaskRepository, IPartRepository partRepository, IMapper mapper)
    {
      _bookingRepository = bookingRepository;
      _customerRepository = customerRepository;
      _vehicleRepository = vehicleRepository;
      _mechanicRepository = mechanicRepository;
      _mechanicTaskRepository = mechanicTaskRepository;
      _partRepository = partRepository;
      _mapper = mapper;
    }

    public async Task<BookingDto> CreateBookingAsync(int customerId, int vehicleId, int mechanicId, CreateBookingDto createBookingDto)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehicleId);
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mechanicId);
      ArgumentNullException.ThrowIfNull(createBookingDto);

      var customer = await _customerRepository.GetCustomerByIdAsync(customerId);

      if(customer is null)
      {
        throw new KeyNotFoundException($"CustomerID: {customerId} was not found.");
      }

      var customerVehicle = await _vehicleRepository.GetVehicleByIdAndCustomerIdAsync(vehicleId, customerId);

      if(customerVehicle is null)
      {
        throw new KeyNotFoundException($"VehicleID: {vehicleId} for CustomerID: {customerId} was not found.");
      }

      var mechanic = await _mechanicRepository.GetMechanicByIdAsync(mechanicId);

      if(mechanic is null)
      {
        throw new KeyNotFoundException($"Mechanic ID: {mechanicId} was not found.");
      }

      if (createBookingDto.AppointmentDate == default)
      {
        throw new ArgumentException("Appointment date is required.");
      }

      if(createBookingDto.AppointmentDate.DayOfWeek == DayOfWeek.Saturday || createBookingDto.AppointmentDate.DayOfWeek == DayOfWeek.Sunday)
      {
        throw new ArgumentException("Invalid date: the garage is closed on weekends.");
      }

      if(createBookingDto.AppointmentDate.TimeOfDay < new TimeSpan(8, 0, 0) || createBookingDto.AppointmentDate.TimeOfDay >= new TimeSpan(17, 0, 0))
      {
        throw new ArgumentException("Invalid time: the garage opening time is (08:00 - 17:00).");
      }

      TimeSpan duration;

      if(!Enum.IsDefined(createBookingDto.BookingType))
      {
        throw new ArgumentException("Booking type is not valid.");
      }

      var booking = new Booking
      {
        MechanicId = mechanicId,
        VehicleId = vehicleId,
        BookingType = createBookingDto.BookingType,
        AppointmentDate = createBookingDto.AppointmentDate,
        BookingStatus = BookingStatus.Confirmed,
        BookingParts = new List<BookingPart>()
      };

      if(createBookingDto.BookingType == BookingType.Service)
      {
        if(!createBookingDto.ServiceKitId.HasValue)
        {
          throw new ArgumentException("Service Kit ID required to complete a service booking.");
        }

        var kit = await _partRepository.GetServiceKitByIdAsync(createBookingDto.ServiceKitId.Value);

        if(kit is null)
        {
          throw new KeyNotFoundException("Service kit not found.");
        }

        if(kit.ServiceKitParts.Any(skp => skp.Quantity > skp.Part.StockQuantity))
        {
          throw new InvalidOperationException("Insufficient stock.");
        }

        booking.BookingParts = kit.ServiceKitParts.Select(skp => new BookingPart
        {
          PartId = skp.PartId,
          Quantity = skp.Quantity
        }).ToList();

        foreach(var kitPart in kit.ServiceKitParts)
        {
          kitPart.Part.StockQuantity -= kitPart.Quantity;
        }

        duration = new TimeSpan(1, 0, 0);
      }
      else
      {
        duration = new TimeSpan(2, 0, 0);
      }

      var endTime = createBookingDto.AppointmentDate + duration;

      if (endTime.TimeOfDay > new TimeSpan(17, 0, 0))
      {
        throw new ArgumentException("Booking cannot extend beyond closing time (17:00).");
      }

      var hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(mechanicId, createBookingDto.AppointmentDate, endTime);

      if (hasOverlap)
      {
        throw new InvalidOperationException("Mechanic already has a booking during this time.");
      }

      var createdBooking = await _bookingRepository.CreateBookingAsync(booking);

      return _mapper.Map<BookingDto>(createdBooking);
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int bookingId)
    {
      var booking = await _bookingRepository.GetBookingByIdAsync(bookingId);

      if(booking is null)
      {
        return null;
      }

      return _mapper.Map<BookingDto>(booking);
    }

    public async Task<IEnumerable<BookingDto>> GetBookingsByDateAsync(DateTime date)
    {
      if (date == default)
      {
        throw new ArgumentException("A valid date must be provided.");
      }

      if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
      {
        throw new ArgumentException("Bookings are not available on weekends.");
      }

      var bookings = await _bookingRepository.GetBookingsByDateAsync(date);

      return _mapper.Map<IEnumerable<BookingDto>>(bookings);
    }

    public async Task<IEnumerable<WeeklyBookingDto>> GetBookingsByWeekAsync(DateTime startDate)
    {
      if (startDate == default)
      {
        throw new ArgumentException("A valid date must be provided.");
      }

      if (startDate.DayOfWeek != DayOfWeek.Monday)
      {
        throw new ArgumentException("Weekly schedule must start from monday.");
      }

      var bookings = await _bookingRepository.GetBookingsByWeekAsync(startDate.Date);

      return _mapper.Map<IEnumerable<WeeklyBookingDto>>(bookings);
    }

    public async Task<IEnumerable<BookingDto>> GetBookingsByVehicleIdAsync(int vehicleId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vehicleId);

      var bookings = await _bookingRepository.GetBookingsByVehicleIdAsync(vehicleId);

      return _mapper.Map<IEnumerable<BookingDto>>(bookings);
    }

    public async Task<MechanicTaskDto> SendMechanicTaskAsync(int bookingId)
    {
      ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bookingId);

      var booking = await _bookingRepository.GetBookingByIdAsync(bookingId);

      if(booking is null)
      {
        throw new KeyNotFoundException($"BookingID: {bookingId} was not found.");
      }

      var task = await _mechanicTaskRepository.GetTaskByBookingIdAsync(bookingId);

      if(task is not null)
      {
        throw new InvalidOperationException("A task already exists for this booking.");
      }

      var mechanicTask = new MechanicTask
      {
        BookingId = booking.BookingId,
        Booking = booking,
        MechanicId = booking.MechanicId,
        Status = MechanicTaskStatus.Pending
      };

      await _mechanicTaskRepository.CreateAsync(mechanicTask,
      task =>
      {
        var mechanicTaskCreatedEvent = new MechanicTaskCreatedEvent
        {
          MechanicTaskId = task.MechanicTaskId,
          BookingId = task.BookingId,
          MechanicId = task.MechanicId
        };

        return new OutboxMessage
        {
          Id = Guid.NewGuid(),
          Type = nameof(MechanicTaskCreatedEvent),
          Content = JsonSerializer.Serialize(mechanicTaskCreatedEvent),
          CreatedAt = DateTime.UtcNow
        };
      });

      return _mapper.Map<MechanicTaskDto>(mechanicTask);
    }
  }
}