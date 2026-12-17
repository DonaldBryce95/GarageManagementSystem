using AutoMapper;
using Castle.Components.DictionaryAdapter.Xml;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Application.Services;
using GarageManagementSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace GarageManagementSystem.Tests
{
  public class VehicleServiceTests
  {
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;

    private readonly Mock<ICustomerRepository> _customerRepositoryMock;

    private readonly Mock<IMapper> _mapperMock;

    private readonly VehicleService _vehicleService;

    public VehicleServiceTests()
    {
      _vehicleRepositoryMock = new Mock<IVehicleRepository>();
      _customerRepositoryMock = new Mock<ICustomerRepository>();
      _mapperMock = new Mock<IMapper>();

      _vehicleService = new VehicleService(_vehicleRepositoryMock.Object, _customerRepositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task AddVehicleAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      int customerId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _vehicleService.AddVehicleAsync(customerId, null!));

      _vehicleRepositoryMock.Verify(x => x.AddVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task AddVehicleAsync_ShouldThrowArgumentOutOfRangeException_WhenCustomerIdIsNegative()
    {
      int customerId = -10;

      var createVehicleDto = new CreateVehicleDto
      {
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _vehicleService.AddVehicleAsync(customerId, createVehicleDto));

      _vehicleRepositoryMock.Verify(x => x.AddVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task AddVehicleAsync_ShouldThrowArgumentException_WhenCustomerDoesNotExist()
    {
      var createVehicleDto = new CreateVehicleDto
      {
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync((Customer?) null);

      await Assert.ThrowsAsync<ArgumentException>(() => _vehicleService.AddVehicleAsync(1, createVehicleDto));

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.AddVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task AddVehicleAsync_ShouldAddVehicle_WhenDataIsValid()
    {
      var customer = new Customer
      {
        CustomerId = 1
      };

      var createVehicleDto = new CreateVehicleDto
      {
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      var vehicle = new Vehicle
      {
        CustomerId = 1,
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      var vehicleDto = new VehicleDto
      {
        VehicleId = 1,
        CustomerId = 1,
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

      _vehicleRepositoryMock.Setup(x => x.AddVehicleAsync(It.IsAny<Vehicle>())).ReturnsAsync(vehicle);

      _mapperMock.Setup(x => x.Map<VehicleDto>(It.IsAny<Vehicle>())).Returns(vehicleDto);

      var result = await _vehicleService.AddVehicleAsync(1, createVehicleDto);

      result.ShouldNotBeNull();
      result.CustomerId.ShouldBe(1);
      result.VehicleId.ShouldBe(1);
      result.Make.ShouldBe("Honda");
      result.Model.ShouldBe("Civic");
      result.RegistrationNumber.ShouldBe("LP607GT");

      _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.AddVehicleAsync(
        It.Is<Vehicle>(v =>
          v.CustomerId == 1 &&
          v.Make == "Honda" &&
          v.Model == "Civic" &&
          v.RegistrationNumber == "LP607GT")),
        Times.Once);

      _mapperMock.Verify(x => x.Map<VehicleDto>(It.IsAny<Vehicle>()), Times.Once);
    }

    [Fact]
    public async Task GetVehicleByIdAsync_ShouldThrowArgumentOutOfRangeException_WhenVehicleIdIsNegative()
    {
      int vehicleId = -24;

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _vehicleService.GetVehicleByIdAsync(vehicleId));

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetVehicleByIdAsync_ShouldReturnNull_WhenVehicleDoesNotExist()
    {
      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAsync(999)).ReturnsAsync((Vehicle?) null);

      var result = await _vehicleService.GetVehicleByIdAsync(999);

      result.ShouldBeNull();

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetVehicleByIdAsync_ShouldReturnVehicle_WhenVehicleExists()
    {
      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1,
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      var vehicleDto = new VehicleDto
      {
        VehicleId = 1,
        CustomerId = 1,
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAsync(1)).ReturnsAsync(vehicle);

      _mapperMock.Setup(x => x.Map<VehicleDto>(It.IsAny<Vehicle>())).Returns(vehicleDto);

      var result = await _vehicleService.GetVehicleByIdAsync(1);

      result.ShouldNotBeNull();
      result.VehicleId.ShouldBe(1);
      result.CustomerId.ShouldBe(1);
      result.Make.ShouldBe("Honda");
      result.Model.ShouldBe("Civic");
      result.RegistrationNumber.ShouldBe("LP607GT");

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(1), Times.Once);

      _mapperMock.Verify(x => x.Map<VehicleDto>(vehicle), Times.Once);
    }

    [Fact]
    public async Task UpdateVehicleAsync_ShouldThrowArgumentOutOfRangeException_WhenVehicleIdIsNegative()
    {
      int vehicleId = -23;

      var updateVehicleDto = new UpdateVehicleDto
      {
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _vehicleService.UpdateVehicleAsync(vehicleId, updateVehicleDto));

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(It.IsAny<int>()), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.UpdateVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task UpdateVehicleAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
    {
      int vehicleId = 1;

      await Assert.ThrowsAsync<ArgumentNullException>(() => _vehicleService.UpdateVehicleAsync(vehicleId, null!));

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(It.IsAny<int>()), Times.Never);

      _vehicleRepositoryMock.Verify(x => x.UpdateVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task UpdateVehicleAsync_ShouldThrowInvalidOperationException_WhenVehicleDoesNotExist()
    {
      var updateVehicleDto = new UpdateVehicleDto
      {
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAsync(999)).ReturnsAsync((Vehicle?) null);

      await Assert.ThrowsAsync<InvalidOperationException>(() => _vehicleService.UpdateVehicleAsync(999, updateVehicleDto));

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(999), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.UpdateVehicleAsync(It.IsAny<Vehicle>()), Times.Never);
    }

    [Fact]
    public async Task UpdateVehicleAsync_ShouldUpdateVehicle_WhenDataIsValid()
    {
      var updateVehicleDto = new UpdateVehicleDto
      {
        Make = "Honda",
        Model = "Accord",
        RegistrationNumber = "BP697AT"
      };

      var vehicle = new Vehicle
      {
        VehicleId = 1,
        CustomerId = 1,
        Make = "Honda",
        Model = "Civic",
        RegistrationNumber = "LP607GT"
      };

      var vehicleDto = new VehicleDto
      {
        VehicleId = 1,
        CustomerId = 1,
        Make = "Honda",
        Model = "Accord",
        RegistrationNumber = "BP697AT"
      };

      _vehicleRepositoryMock.Setup(x => x.GetVehicleByIdAsync(1)).ReturnsAsync(vehicle);

      _vehicleRepositoryMock.Setup(x => x.UpdateVehicleAsync(It.IsAny<Vehicle>())).ReturnsAsync(vehicle);

      _mapperMock.Setup(x => x.Map<VehicleDto>(It.IsAny<Vehicle>())).Returns(vehicleDto);

      var result = await _vehicleService.UpdateVehicleAsync(1, updateVehicleDto);

      result.ShouldNotBeNull();
      result.VehicleId.ShouldBe(1);
      result.CustomerId.ShouldBe(1);
      result.Make.ShouldBe("Honda");
      result.Model.ShouldBe("Accord");
      result.RegistrationNumber.ShouldBe("BP697AT");

      _vehicleRepositoryMock.Verify(x => x.GetVehicleByIdAsync(1), Times.Once);

      _mapperMock.Verify(x => x.Map<VehicleDto>(It.IsAny<Vehicle>()), Times.Once);

      _vehicleRepositoryMock.Verify(x => x.UpdateVehicleAsync(
        It.Is<Vehicle>(v =>
          v.CustomerId == 1 &&
          v.VehicleId == 1 &&
          v.Make == "Honda" &&
          v.Model == "Accord" &&
          v.RegistrationNumber == "BP697AT")),
        Times.Once);
    }
  }
}