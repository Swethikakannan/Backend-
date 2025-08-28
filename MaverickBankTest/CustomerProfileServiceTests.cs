using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace MaverickBank.Tests
{
    [TestFixture]
    public class CustomerProfileServiceTests
    {
        private Mock<ICustomerProfileRepository> _repoMock;
        private CustomerProfileService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<ICustomerProfileRepository>();
            _service = new CustomerProfileService(_repoMock.Object);
        }

        [Test]
        public void AddCustomer_ShouldReturnSuccessMessage_WhenCalledWithDto()
        {
            var dto = new CustomerProfileDto
            {
                UserId = 1,
                FullName = "Test User",
                GenderId = 1,
                Dob = DateTime.Parse("1990-01-01"),
                PhoneNumber = "1234567890",
                AadharNumber = "1234-5678-9012",
                PanNumber = "ABCDE1234F",
                Address = "123 Street",
                City = "Test City",
                State = "Test State"
            };

            _repoMock.Setup(r => r.AddCustomer(It.IsAny<CustomerProfile>())).Verifiable();
            _repoMock.Setup(r => r.Save()).Returns(true);

            var result = _service.AddCustomer(dto);

            Assert.AreEqual("Customer created successfully!", result);
            _repoMock.Verify(r => r.AddCustomer(It.IsAny<CustomerProfile>()), Times.Once);
            _repoMock.Verify(r => r.Save(), Times.Once);
        }

        [Test]
        public void GetCustomer_ShouldReturnCustomer_WhenCustomerExists()
        {
            var customer = new CustomerProfile { CustomerId = 1, FullName = "Test User" };
            _repoMock.Setup(r => r.GetCustomerById(1)).Returns(customer);

            var result = _service.GetCustomer(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("Test User", result.FullName);
        }

        [Test]
        public void GetAll_ShouldReturnListOfCustomers()
        {
            var list = new List<CustomerProfile>
            {
                new CustomerProfile { CustomerId = 1, FullName = "User One" },
                new CustomerProfile { CustomerId = 2, FullName = "User Two" }
            };
            _repoMock.Setup(r => r.GetAllCustomers()).Returns(list);

            var result = _service.GetAll();

            Assert.IsNotNull(result);
            Assert.AreEqual(2, ((List<CustomerProfile>)result).Count);
        }

        [Test]
        public void AddCustomer_ShouldReturnTrue_WhenCustomerEntityAdded()
        {
            var customer = new CustomerProfile { CustomerId = 1, FullName = "New User" };
            _repoMock.Setup(r => r.AddCustomer(customer)).Verifiable();
            _repoMock.Setup(r => r.Save()).Returns(true);

            var result = _service.AddCustomer(customer);

            Assert.IsTrue(result);
            _repoMock.Verify(r => r.AddCustomer(customer), Times.Once);
            _repoMock.Verify(r => r.Save(), Times.Once);
        }

        [Test]
        public void UpdateCustomerProfile_ShouldReturnTrue_WhenCustomerExists()
        {
            var customer = new CustomerProfile { CustomerId = 1, PhoneNumber = "111", City = "OldCity", State = "OldState" };
            _repoMock.Setup(r => r.GetCustomerById(1)).Returns(customer);
            _repoMock.Setup(r => r.Save()).Returns(true);

            var updatedData = new UpdateCustomerProfileDto
            {
                PhoneNumber = "9999999999",
                City = "NewCity",
                State = "NewState"
            };

            var result = _service.UpdateCustomerProfile(1, updatedData);

            Assert.IsTrue(result);
            Assert.AreEqual("9999999999", customer.PhoneNumber);
            Assert.AreEqual("NewCity", customer.City);
            Assert.AreEqual("NewState", customer.State);
            _repoMock.Verify(r => r.Save(), Times.Once);
        }

        [Test]
        public void UpdateCustomerProfile_ShouldReturnFalse_WhenCustomerNotFound()
        {
            _repoMock.Setup(r => r.GetCustomerById(It.IsAny<int>())).Returns((CustomerProfile)null);

            var updatedData = new UpdateCustomerProfileDto
            {
                PhoneNumber = "9999999999",
                City = "NewCity",
                State = "NewState"
            };

            var result = _service.UpdateCustomerProfile(999, updatedData);

            Assert.IsFalse(result);
            _repoMock.Verify(r => r.Save(), Times.Never);
        }
    }
}
