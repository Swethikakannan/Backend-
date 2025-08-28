using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using MaverickBank.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Tests
{
    [TestFixture]
    public class EmployeeServiceTests
    {
        private Mock<IEmployeeRepository> _employeeRepoMock;
        private Mock<IBranchRepository> _branchRepoMock;
        private EmployeeService _service;

        [SetUp]
        public void Setup()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _branchRepoMock = new Mock<IBranchRepository>();

            _service = new EmployeeService(_employeeRepoMock.Object, _branchRepoMock.Object);
        }

        [Test]
        public async Task AddEmployeeAsync_ShouldReturnEmployeeResponseDto_WhenValid()
        {
            var dto = new EmployeeRequestDto
            {
                UserId = 1,
                FullName = "Test Employee",
                BranchId = 1,
                Email = "test@example.com",
                PhoneNumber = "1234567890"
            };

            var branch = new BranchMaster { BranchId = 1, BranchName = "Main Branch" };
            _branchRepoMock.Setup(b => b.GetBranchByIdAsync(dto.BranchId)).ReturnsAsync(branch);

            var employee = new Employee
            {
                EmployeeId = 10,
                UserId = dto.UserId,
                FullName = dto.FullName,
                BranchId = dto.BranchId,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                JoinedDate = DateTime.Now,
                Branch = branch
            };
            _employeeRepoMock.Setup(e => e.AddAsync(It.IsAny<Employee>())).ReturnsAsync(employee);

            var result = await _service.AddEmployeeAsync(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual(10, result.EmployeeId);
            Assert.AreEqual("Test Employee", result.FullName);
            Assert.AreEqual("Main Branch", result.BranchName);
            Assert.AreEqual("test@example.com", result.Email);
        }

        [Test]
        public void AddEmployeeAsync_ShouldThrowNotFoundException_WhenBranchNotFound()
        {
            _branchRepoMock.Setup(b => b.GetBranchByIdAsync(It.IsAny<int>())).ReturnsAsync((BranchMaster)null);

            var dto = new EmployeeRequestDto { BranchId = 99 };

            Assert.ThrowsAsync<NotFoundException>(() => _service.AddEmployeeAsync(dto));
        }

        [Test]
        public async Task GetAllEmployeesAsync_ShouldReturnListOfEmployeeResponseDto()
        {
            var employees = new List<Employee>
            {
                new Employee
                {
                    EmployeeId = 1,
                    FullName = "Emp One",
                    Branch = new BranchMaster { BranchName = "Branch 1" },
                    Email = "emp1@test.com",
                    PhoneNumber = "1111111111",
                    JoinedDate = DateTime.Today
                },
                new Employee
                {
                    EmployeeId = 2,
                    FullName = "Emp Two",
                    Branch = new BranchMaster { BranchName = "Branch 2" },
                    Email = "emp2@test.com",
                    PhoneNumber = "2222222222",
                    JoinedDate = DateTime.Today
                }
            };
            _employeeRepoMock.Setup(e => e.GetAllAsync()).ReturnsAsync(employees);

            var result = await _service.GetAllEmployeesAsync();

            Assert.AreEqual(2, result.Count());
            Assert.AreEqual("Emp One", result.First().FullName);
        }

        [Test]
        public async Task GetEmployeeByIdAsync_ShouldReturnEmployeeResponseDto_WhenExists()
        {
            var emp = new Employee
            {
                EmployeeId = 5,
                FullName = "John Doe",
                Branch = new BranchMaster { BranchName = "HQ" },
                Email = "john@example.com",
                PhoneNumber = "123456789",
                JoinedDate = DateTime.Today
            };
            _employeeRepoMock.Setup(e => e.GetByIdAsync(5)).ReturnsAsync(emp);

            var result = await _service.GetEmployeeByIdAsync(5);

            Assert.IsNotNull(result);
            Assert.AreEqual("John Doe", result.FullName);
        }

        [Test]
        public void GetEmployeeByIdAsync_ShouldThrowNotFoundException_WhenNotFound()
        {
            _employeeRepoMock.Setup(e => e.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Employee)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetEmployeeByIdAsync(999));
        }

        [Test]
        public async Task UpdateEmployeeAsync_ShouldReturnTrue_WhenUpdated()
        {
            var existingEmployee = new Employee
            {
                EmployeeId = 1,
                FullName = "Old Name",
                BranchId = 1,
                Email = "old@example.com",
                PhoneNumber = "1111111"
            };
            _employeeRepoMock.Setup(e => e.GetByIdAsync(1)).ReturnsAsync(existingEmployee);
            _employeeRepoMock.Setup(e => e.UpdateAsync(existingEmployee)).ReturnsAsync(true);

            var dto = new EmployeeRequestDto
            {
                FullName = "New Name",
                BranchId = 2,
                Email = "new@example.com",
                PhoneNumber = "2222222"
            };

            var result = await _service.UpdateEmployeeAsync(1, dto);

            Assert.IsTrue(result);
            Assert.AreEqual("New Name", existingEmployee.FullName);
            Assert.AreEqual(2, existingEmployee.BranchId);
            Assert.AreEqual("new@example.com", existingEmployee.Email);
        }

        [Test]
        public void UpdateEmployeeAsync_ShouldThrowNotFoundException_WhenEmployeeNotFound()
        {
            _employeeRepoMock.Setup(e => e.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Employee)null);

            var dto = new EmployeeRequestDto
            {
                FullName = "Name",
                BranchId = 1,
                Email = "email@test.com",
                PhoneNumber = "12345"
            };

            Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateEmployeeAsync(99, dto));
        }

        [Test]
        public async Task DeleteEmployeeAsync_ShouldReturnTrue_WhenDeleted()
        {
            _employeeRepoMock.Setup(e => e.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _service.DeleteEmployeeAsync(1);

            Assert.IsTrue(result);
        }

    }
}
