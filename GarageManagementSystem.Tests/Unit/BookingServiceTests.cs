using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Events;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Application.Services;
using GarageManagementSystem.Domain.Entities;
using MassTransit;
using Moq;
using Shouldly;

namespace GarageManagementSystem.Tests.Unit
{
  public class BookingServiceTests
  {
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;

    private readonly Mock<ICustomerRepository> _customerRepositoryMock;

    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;

    private readonly Mock<IMechanicRepository> _mechanicRepositoryMock;

    private readonly Mock<IMechanicTaskRepository> _mechanicTaskRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly Mock<IEventPublisher> _eventPublisher;

    private readonly Mock<IPartRepository> _partRepositoryMock;

    private readonly BookingService _bookingService;

    public BookingServiceTests()
    {
      _bookingRepositoryMock = new Mock<IBookingRepository>();
      _customerRepositoryMock = new Mock<ICustomerRepository>();
      _vehicleRepositoryMock = new Mock<IVehicleRepository>();
      _mechanicRepositoryMock = new Mock<IMechanicRepository>();
      _mechanicTaskRepositoryMock = new Mock<IMechanicTaskRepository>();
      _partRepositoryMock = new Mock<IPartRepository>();
      _mapperMock = new Mock<IMapper>();
      _eventPublisher = new Mock<IEventPublisher>();

      _bookingService = new BookingService(_bookingRepositoryMock.Object, _customerRepositoryMock.Object, _vehicleRepositoryMock.Object, _mechanicRepositoryMock.Object, _mechanicTaskRepositoryMock.Object, _partRepositoryMock.Object, _mapperMock.Object, _eventPublisher.Object);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentOutOfRangeException_WhenCustomerIdIsNegative()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);
      int customerId = -45;
      int vehicleId = 1;
      int mechanicId = 1;

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _bookingService.CreateBookingAsync(customerId, vehicleId, mechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(customerId), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(vehicleId, customerId), Times.Never);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentOutOfRangeException_WhenVehicleIdIsNegative()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);
      int customerId = 1;
      int vehicleId = -45;
      int mechanicId = 1;

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _bookingService.CreateBookingAsync(customerId, vehicleId, mechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(customerId), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(vehicleId, customerId), Times.Never);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentOutOfRangeException_WhenMechanicIdIsNegative()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);
      int customerId = 1;
      int vehicleId = 1;
      int mechanicId = -45;

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _bookingService.CreateBookingAsync(customerId, vehicleId, mechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(customerId), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(vehicleId, customerId), Times.Never);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      int customerId = 1;
      int vehicleId = 1;
      int mechanicId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _bookingService.CreateBookingAsync(customerId, vehicleId, mechanicId, null!));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(customerId), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(vehicleId, customerId), Times.Never);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowInvalidOperationException_WhenCustomerDoesNotExist()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);
      int vehicleId = 1;
      int mechanicId = 1;

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(999)).ReturnsAsync((Customer?) null);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateBookingAsync(999, vehicleId, mechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(999), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(vehicleId, 999), Times.Never);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowInvalidOperationException_WhenVehicleDoesNotBelongToCustomer()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);
      int mechanicId = 1;

      var customer = new Customer
      {
        CustomerId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(999, 1)).ReturnsAsync((Vehicle?) null);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateBookingAsync(1, 999, mechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(999, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(mechanicId), Times.Never);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowInvalidOperationException_WhenMechanicDoesNotExist()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);

      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = appointmentDate
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(999)).ReturnsAsync((Mechanic?) null);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, 999, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(999), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentException_WhenAppointmentDateIsInvalid()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = DateTime.MinValue
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentException_WhenAppointmentDateIsNotAWeekday()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = new DateTime(2027, 1, 9, 9, 0, 0)
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentException_WhenAppointmentIsOutOfHours()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        BookingType = Domain.Entities.BookingType.Service,
        AppointmentDate = new DateTime(2027, 1, 11, 3, 0, 0)
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowInvalidOperationException_WhenBookingTypeIsNotDefined()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 9, 0, 0),
        BookingType = (BookingType)999
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowArgumentException_WhenBookingWouldFinishAfterClosingTime()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 16, 0, 0),
        BookingType = BookingType.Repair
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldThrowInvalidOperationException_WhenBookingOverlapExists()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 12, 0, 0),
        BookingType = BookingType.Repair
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      _bookingRepositoryMock.Setup(x => x.HasOverlappingBookingAsync(mechanic.MechanicId, createBookingDto.AppointmentDate, createBookingDto.AppointmentDate.AddHours(2))).ReturnsAsync(true);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.HasOverlappingBookingAsync(mechanic.MechanicId, createBookingDto.AppointmentDate,createBookingDto.AppointmentDate.AddHours(2)), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.IsAny<Booking>()), Times.Never);
    }

    [Fact]
    public async Task CreateBookingAsync_ShouldReturnBookingDto_WhenDataIsValid()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1
      };

      var mechanic = new Mechanic
      {
        MechanicId = 1
      };

      var createBookingDto = new CreateBookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 12, 0, 0),
        BookingType = BookingType.Repair
      };

      var booking = new Booking
      {
        BookingId = 1,
        MechanicId = 1,
        VehicleId = 1,
        BookingStatus = BookingStatus.Confirmed,
        BookingType = BookingType.Repair,
        AppointmentDate = new DateTime(2027, 1, 11, 12, 0, 0)
      };

      var bookingDto = new BookingDto
      {
        BookingId = 1,
        MechanicId = 1,
        VehicleId = 1,
        BookingStatus = BookingStatus.Confirmed,
        BookingType = BookingType.Repair,
        AppointmentDate = new DateTime(2027, 1, 11, 12, 0, 0)
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAndCustomerIdAsync(vehicle.VehicleId, customer.CustomerId)).ReturnsAsync(vehicle);

      _mechanicRepositoryMock.Setup(x => x.GetMechanicByIdAsync(1)).ReturnsAsync(mechanic);

      _bookingRepositoryMock.Setup(x => x.HasOverlappingBookingAsync(mechanic.MechanicId, createBookingDto.AppointmentDate, createBookingDto.AppointmentDate.AddHours(2))).ReturnsAsync(false);

      _bookingRepositoryMock.Setup(x => x.CreateBookingAsync(It.IsAny<Booking>())).ReturnsAsync(booking);

      _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

      var result = await _bookingService.CreateBookingAsync(customer.CustomerId, vehicle.VehicleId, mechanic.MechanicId, createBookingDto);

      result.BookingId.ShouldBe(1);
      result.MechanicId.ShouldBe(1);
      result.VehicleId.ShouldBe(1);
      result.BookingStatus.ShouldBe(BookingStatus.Confirmed);
      result.BookingType.ShouldBe(BookingType.Repair);
      result.AppointmentDate.ShouldBe(new DateTime(2027, 1, 11, 12, 0, 0));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAndCustomerIdAsync(1, 1), Times.Once);

      _mechanicRepositoryMock.Verify(x => x.GetMechanicByIdAsync(1), Times.Once);

      _bookingRepositoryMock.Verify(x => x.HasOverlappingBookingAsync(mechanic.MechanicId, createBookingDto.AppointmentDate,createBookingDto.AppointmentDate.AddHours(2)), Times.Once);

      _bookingRepositoryMock.Verify(x => x.CreateBookingAsync(It.Is<Booking>(b =>
        b.MechanicId == 1 &&
        b.VehicleId == 1 &&
        b.BookingStatus == BookingStatus.Confirmed &&
        b.BookingType == BookingType.Repair &&
        b.AppointmentDate == createBookingDto.AppointmentDate)),
      Times.Once);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ShouldReturnNull_WhenBookingDoesNotExist()
    {
      _bookingRepositoryMock.Setup(x => x.GetBookingByIdAsync(999)).ReturnsAsync((Booking?) null);

      var result = await _bookingService.GetBookingByIdAsync(999);

      result.ShouldBeNull();

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetBookingByIdAsync_ShouldReturnBookingDto_WhenBookingExists()
    {
      var booking = new Booking
      {
        BookingId = 1,
        MechanicId = 1,
        VehicleId = 1,
        BookingStatus = BookingStatus.Confirmed
      };

      var bookingDto = new BookingDto
      {
        BookingId = 1,
        MechanicId = 1,
        VehicleId = 1,
        BookingStatus = BookingStatus.Confirmed
      };

      _bookingRepositoryMock.Setup(x => x.GetBookingByIdAsync(1)).ReturnsAsync(booking);

      _mapperMock.Setup(x => x.Map<BookingDto>(booking)).Returns(bookingDto);

      var result = await _bookingService.GetBookingByIdAsync(1);

      result.ShouldNotBeNull();
      result.BookingId.ShouldBe(1);
      result.MechanicId.ShouldBe(1);
      result.VehicleId.ShouldBe(1);
      result.BookingStatus.ShouldBe(BookingStatus.Confirmed);

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(1), Times.Once);

      _mapperMock.Verify(x => x.Map<BookingDto>(booking), Times.Once);
    }

    [Fact]
    public async Task GetBookingsByDateAsync_ShouldThrowArgumentException_WhenDateIsNotValid()
    {
      var appointmentDate = DateTime.MinValue;

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.GetBookingsByDateAsync(appointmentDate));

      _bookingRepositoryMock.Verify(x => x.GetBookingsByDateAsync(appointmentDate), Times.Never);

    }

    [Fact]
    public async Task GetBookingsByDateAsync_ShouldThrowArgumentException_WhenDateIsNotAWeekday()
    {
      var appointmentDate = new DateTime(2027, 1, 9, 9, 0, 0);

      await Assert.ThrowsAsync<ArgumentException>(() => _bookingService.GetBookingsByDateAsync(appointmentDate));

      _bookingRepositoryMock.Verify(x => x.GetBookingsByDateAsync(appointmentDate), Times.Never);
    }

    [Fact]
    public async Task GetBookingsByDateAsync_ShouldReturnBookings_WhenDataIsValid()
    {
      var appointmentDate = new DateTime(2027, 1, 11, 9, 0, 0);

      var booking1 = new Booking
      {
        AppointmentDate = new DateTime(2027, 1, 11, 9, 0, 0)
      };

      var booking2 = new Booking
      {
        AppointmentDate = new DateTime(2027, 1, 11, 11, 0, 0)
      };

      var bookingDto1 = new BookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 9, 0, 0)
      };

      var bookingDto2 = new BookingDto
      {
        AppointmentDate = new DateTime(2027, 1, 11, 11, 0, 0)
      };

      var bookings = new List<Booking>
      {
        booking1,
        booking2
      };

      var bookingsDto = new List<BookingDto>
      {
        bookingDto1,
        bookingDto2
      };

      _bookingRepositoryMock.Setup(x => x.GetBookingsByDateAsync(appointmentDate)).ReturnsAsync(bookings);

      _mapperMock.Setup(x => x.Map<IEnumerable<BookingDto>>(bookings)).Returns(bookingsDto);

      var result = await _bookingService.GetBookingsByDateAsync(appointmentDate);

      result.ShouldNotBeNull();

      var resultList = result.ToList();

      resultList.Count.ShouldBe(2);

      resultList[0].AppointmentDate.ShouldBe(new DateTime(2027, 1, 11, 9, 0, 0));

      resultList[1].AppointmentDate.ShouldBe(new DateTime(2027, 1, 11, 11, 0, 0));

      _bookingRepositoryMock.Verify(x => x.GetBookingsByDateAsync(appointmentDate), Times.Once);

      _mapperMock.Verify(x => x.Map<IEnumerable<BookingDto>>(bookings), Times.Once);
    }

    [Fact]
    public async Task SendMechanicTaskAsync_ShouldThrowArgumentOutOfRangeException_WhenBookingIdIsNegative()
    {
      int bookingId = -42;

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _bookingService.SendMechanicTaskAsync(bookingId));

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(bookingId), Times.Never);

      _mechanicTaskRepositoryMock.Verify(x => x.GetTaskByBookingIdAsync(bookingId), Times.Never);

      _mechanicTaskRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<MechanicTask>()), Times.Never);
    }

    [Fact]
    public async Task SendMechanicTaskAsync_ShouldThrowKeyNotFoundException_WhenBookingDoesNotExist()
    {
      int bookingId = 1;

      _bookingRepositoryMock.Setup(x => x.GetBookingByIdAsync(bookingId)).ReturnsAsync((Booking?) null);

      await Assert.ThrowsAsync<KeyNotFoundException>(() => _bookingService.SendMechanicTaskAsync(bookingId));

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(bookingId), Times.Once);

      _mechanicTaskRepositoryMock.Verify(x => x.GetTaskByBookingIdAsync(bookingId), Times.Never);

      _mechanicTaskRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<MechanicTask>()), Times.Never);
    }

    [Fact]
    public async Task SendMechanicTaskAsync_ShouldInvalidOperationException_WhenMechanicTaskAlreadyExists()
    {
      var booking = new Booking
      {
        BookingId = 1
      };

      var mechanicTask = new MechanicTask
      {
        MechanicTaskId = 1,
        BookingId = 1,
        MechanicId = 1
      };

      _bookingRepositoryMock.Setup(x => x.GetBookingByIdAsync(booking.BookingId)).ReturnsAsync(booking);

      _mechanicTaskRepositoryMock.Setup(x => x.GetTaskByBookingIdAsync(booking.BookingId)).ReturnsAsync(mechanicTask);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _bookingService.SendMechanicTaskAsync(booking.BookingId));

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(booking.BookingId), Times.Once);

      _mechanicTaskRepositoryMock.Verify(x => x.GetTaskByBookingIdAsync(booking.BookingId), Times.Once);

      _mechanicTaskRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<MechanicTask>()), Times.Never);
    }

    [Fact]
    public async Task SendMechanicTaskAsync_ShouldSaveTaskAndPublishEvent_WhenDataIsValid()
    {
      var booking = new Booking
      {
        BookingId = 1,
        MechanicId = 1,
        VehicleId = 1,
        BookingStatus = BookingStatus.Pending,
        BookingType = BookingType.Service
      };

      var mechanicTaskDto = new MechanicTaskDto
      {
        MechanicTaskId = 1,
        BookingId = 1,
        MechanicId = 1,
        Status = MechanicTaskStatus.Pending
      };

      _bookingRepositoryMock.Setup(x => x.GetBookingByIdAsync(booking.BookingId)).ReturnsAsync(booking);

      _mechanicTaskRepositoryMock.Setup(x => x.GetTaskByBookingIdAsync(booking.BookingId)).ReturnsAsync((MechanicTask?) null);

      _mapperMock.Setup(x => x.Map<MechanicTaskDto>(It.IsAny<MechanicTask>())).Returns(mechanicTaskDto);

      _mechanicTaskRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<MechanicTask>())).Callback<MechanicTask>(mt => mt.MechanicTaskId = 1).Returns(Task.CompletedTask);

      var result = await _bookingService.SendMechanicTaskAsync(booking.BookingId);

      result.BookingId.ShouldBe(booking.BookingId);
      result.MechanicId.ShouldBe(booking.MechanicId);
      result.Status.ShouldBe(MechanicTaskStatus.Pending);

      _bookingRepositoryMock.Verify(x => x.GetBookingByIdAsync(booking.BookingId), Times.Once);

      _mechanicTaskRepositoryMock.Verify(x => x.GetTaskByBookingIdAsync(booking.BookingId), Times.Once);

      _mechanicTaskRepositoryMock.Verify(x => x.CreateAsync(It.Is<MechanicTask>(mt => mt.BookingId == booking.BookingId && mt.MechanicId == booking.MechanicId && mt.Status == MechanicTaskStatus.Pending)), Times.Once);

      _eventPublisher.Verify(x => x.PublishAsync(It.Is<MechanicTaskCreatedEvent>(e => e.MechanicTaskId == mechanicTaskDto.MechanicTaskId && e.BookingId == booking.BookingId && e.MechanicId == booking.MechanicId)), Times.Once);
    }
  }
}