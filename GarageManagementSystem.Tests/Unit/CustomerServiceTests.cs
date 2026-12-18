using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Application.Interfaces;
using GarageManagementSystem.Application.Services;
using GarageManagementSystem.Domain.Entities;
using Moq;
using Shouldly;

namespace GarageManagementSystem.Tests.Unit
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepositoryMock;

        private readonly Mock<IMapper> _mapperMock;

        private readonly CustomerService _customerService;

        public CustomerServiceTests()
        {
            _customerRepositoryMock = new Mock<ICustomerRepository>();
            _mapperMock = new Mock<IMapper>();

            _customerService = new CustomerService(_customerRepositoryMock.Object, _mapperMock.Object);
        }

        [Fact]
        public async Task AddCustomerAsyncShouldThrowNullException_WhenDtoIsNull()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() =>_customerService.AddCustomerAsync(null!));
        }

        [Fact]
        public async Task AddCustomerAsync_ReturnsCustomerDto_WhenDataIsValid()
        {
            var createCustomerDto = new CreateCustomerDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            var customer = new Customer
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            var customerDto = new CustomerDto
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            _customerRepositoryMock.Setup(x => x.AddCustomerAsync(It.IsAny<Customer>())).ReturnsAsync(customer);

            _mapperMock.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>())).Returns(customerDto);

            var result = await _customerService.AddCustomerAsync(createCustomerDto);

            result.ShouldNotBeNull();
            result.CustomerId.ShouldBe(1);
            result.FirstName.ShouldBe("John");
            result.LastName.ShouldBe("Smith");
            result.Email.ShouldBe("JohnSmith@example.com");
            result.PhoneNumber.ShouldBe("07363838383");

            _customerRepositoryMock.Verify(x => x.AddCustomerAsync(It.IsAny<Customer>()), Times.Once);

            _mapperMock.Verify(x => x.Map<CustomerDto>(It.IsAny<Customer>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCustomerAsync_ShouldThrowArgumentNullException_WhenDtoIsNull()
        {
            int customerId = 1;

            await Assert.ThrowsAsync<ArgumentNullException>(() => _customerService.UpdateCustomerAsync(customerId, null!));
        }

        [Fact]
        public async Task UpdateCustomerAsync_ShouldThrowArgumentOutOfRangeException_WhenCustomerIdIsNegative()
        {
            int customerId = -40;

            var updateCustomerDto = new UpdateCustomerDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _customerService.UpdateCustomerAsync(customerId, updateCustomerDto));
        }

        [Fact]
        public async Task UpdateCustomerAsync_ShouldThrowInvalidOperationException_WhenExistingCustomerDoesNotExist()
        {
            var updateCustomerDto = new UpdateCustomerDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync((Customer?) null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _customerService.UpdateCustomerAsync(1, updateCustomerDto));

            _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

            _customerRepositoryMock.Verify(x => x.UpdateCustomerAsync(It.IsAny<Customer>()), Times.Never);
        }

        [Fact]
        public async Task UpdateCustomerAsync_ShouldUpdateCustomer_WhenDataIsValid()
        {
            var customer = new Customer
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            var updateCustomerDto = new UpdateCustomerDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmithNew@example.com",
                PhoneNumber = "07363838484"
            };

            var customerDto = new CustomerDto
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmithNew@example.com",
                PhoneNumber = "07363838484"
            };

            _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

            _customerRepositoryMock.Setup(x => x.UpdateCustomerAsync(It.IsAny<Customer>())).ReturnsAsync(customer);

            _mapperMock.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>())).Returns(customerDto);

            var result = await _customerService.UpdateCustomerAsync(1, updateCustomerDto);

            result.ShouldNotBeNull();
            result.CustomerId.ShouldBe(1);
            result.FirstName.ShouldBe("John");
            result.LastName.ShouldBe("Smith");
            result.Email.ShouldBe("JohnSmithNew@example.com");
            result.PhoneNumber.ShouldBe("07363838484");

            customer.Email.ShouldBe("JohnSmithNew@example.com");
            customer.PhoneNumber.ShouldBe("07363838484");

            _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

            _customerRepositoryMock.Verify(x => x.UpdateCustomerAsync(It.IsAny<Customer>()), Times.Once);

            _mapperMock.Verify(x => x.Map<CustomerDto>(It.IsAny<Customer>()), Times.Once);
        }

        [Fact]
        public async Task GetCustomerByIdAsync_ShouldThrowArgumentOutOfRangeException_WhenCustomerIdIsNegative()
        {
            int customerId = -24;

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _customerService.GetCustomerByIdAsync(customerId));
        }

        [Fact]
        public async Task GetCustomerByIdAsync_ShouldReturnNull_WhenCustomerDoesNotExist()
        {
            _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(999)).ReturnsAsync((Customer?) null);

            var result = await _customerService.GetCustomerByIdAsync(999);

            result.ShouldBeNull();

            _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(999), Times.Once);
        }

        [Fact]
        public async Task GetCustomerByIdAsync_ShouldReturnCustomerDto_WhenCustomerExists()
        {
            var customer = new Customer
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            var customerDto = new CustomerDto
            {
                CustomerId = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "JohnSmith@example.com",
                PhoneNumber = "07363838383"
            };

            _customerRepositoryMock.Setup(x => x.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

            _mapperMock.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>())).Returns(customerDto);

            var result = await _customerService.GetCustomerByIdAsync(1);

            result.ShouldNotBeNull();
            result.CustomerId.ShouldBe(1);
            result.FirstName.ShouldBe("John");
            result.LastName.ShouldBe("Smith");
            result.Email.ShouldBe("JohnSmith@example.com");
            result.PhoneNumber.ShouldBe("07363838383");

            _customerRepositoryMock.Verify(x => x.GetCustomerByIdAsync(1), Times.Once);

            _mapperMock.Verify(x => x.Map<CustomerDto>(It.IsAny<Customer>()), Times.Once);   
        }
    }
}
