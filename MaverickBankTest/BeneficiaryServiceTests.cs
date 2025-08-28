using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MaverickBank.Tests
{
    [TestFixture]
    public class BeneficiaryServiceTests
    {
        private Mock<IBeneficiaryRepository> _beneficiaryRepoMock;
        private Mock<ICustomerProfileRepository> _customerRepoMock;
        private Mock<IBranchRepository> _branchRepoMock;
        private BeneficiaryService _beneficiaryService;

        [SetUp]
        public void Setup()
        {
            _beneficiaryRepoMock = new Mock<IBeneficiaryRepository>();
            _customerRepoMock = new Mock<ICustomerProfileRepository>();
            _branchRepoMock = new Mock<IBranchRepository>();

            _beneficiaryService = new BeneficiaryService(
                _beneficiaryRepoMock.Object,
                _customerRepoMock.Object,
                _branchRepoMock.Object);
        }

        [Test]
        public async Task AddBeneficiaryAsync_ReturnsResponseDto_WhenValidInput()
        {
            var dto = new BeneficiaryRequestDto
            {
                CustomerId = 1,
                BeneficiaryName = "John Doe",
                BeneficiaryAccountNumber = 1234567890,
                BankName = "Test Bank",
                BranchId = 10,
                IfscCode = "IFSC0001"
            };

            var customer = new CustomerProfile { CustomerId = 1 };
            var branch = new BranchMaster { BranchId = 10, BranchName = "Main Branch" };
            var beneficiary = new Beneficiary
            {
                BeneficiaryId = 100,
                CustomerId = dto.CustomerId,
                BeneficiaryName = dto.BeneficiaryName,
                BeneficiaryAccountNumber = dto.BeneficiaryAccountNumber,
                BankName = dto.BankName,
                BranchId = dto.BranchId,
                Branch = branch,
                IfscCode = dto.IfscCode,
                AddedDate = DateTime.Now
            };

            _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(dto.CustomerId)).ReturnsAsync(customer);
            _branchRepoMock.Setup(r => r.GetBranchByIdAsync(dto.BranchId)).ReturnsAsync(branch);
            _beneficiaryRepoMock.Setup(r => r.AddBeneficiaryAsync(It.IsAny<Beneficiary>())).ReturnsAsync(beneficiary);

            var result = await _beneficiaryService.AddBeneficiaryAsync(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual(100, result.BeneficiaryId);
            Assert.AreEqual("John Doe", result.BeneficiaryName);
            Assert.AreEqual("Main Branch", result.BranchName);
            Assert.AreEqual("IFSC0001", result.IfscCode);
        }

        [Test]
        public void AddBeneficiaryAsync_ThrowsNotFoundException_WhenCustomerNotFound()
        {
            _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(It.IsAny<int>())).ReturnsAsync((CustomerProfile)null);

            var dto = new BeneficiaryRequestDto { CustomerId = 99, BranchId = 1 };

            Assert.ThrowsAsync<NotFoundException>(async () =>
            {
                await _beneficiaryService.AddBeneficiaryAsync(dto);
            });
        }

        [Test]
        public void AddBeneficiaryAsync_ThrowsNotFoundException_WhenBranchNotFound()
        {
            _customerRepoMock.Setup(r => r.GetCustomerByIdAsync(It.IsAny<int>())).ReturnsAsync(new CustomerProfile());
            _branchRepoMock.Setup(r => r.GetBranchByIdAsync(It.IsAny<int>())).ReturnsAsync((BranchMaster)null);

            var dto = new BeneficiaryRequestDto { CustomerId = 1, BranchId = 99 };

            Assert.ThrowsAsync<NotFoundException>(async () =>
            {
                await _beneficiaryService.AddBeneficiaryAsync(dto);
            });
        }

        [Test]
        public async Task GetBeneficiariesByCustomerIdAsync_ReturnsListOfBeneficiaries()
        {
            int customerId = 1;
            var branch = new BranchMaster { BranchId = 10, BranchName = "Main Branch" };

            var beneficiaryList = new List<Beneficiary>
            {
                new Beneficiary
                {
                    BeneficiaryId = 101,
                    CustomerId = customerId,
                    BeneficiaryName = "John Doe",
                    BeneficiaryAccountNumber = 1234567890,
                    BankName = "Test Bank",
                    BranchId = 10,
                    Branch = branch,
                    IfscCode = "IFSC0001",
                    AddedDate = DateTime.Now
                }
            };

            _beneficiaryRepoMock.Setup(r => r.GetBeneficiariesByCustomerIdAsync(customerId)).ReturnsAsync(beneficiaryList);

            var result = await _beneficiaryService.GetBeneficiariesByCustomerIdAsync(customerId);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("John Doe", result.First().BeneficiaryName);
            Assert.AreEqual("Main Branch", result.First().BranchName);
        }

        [Test]
        public async Task DeleteBeneficiaryAsync_ReturnsTrue_WhenDeleted()
        {
            int beneficiaryId = 101;
            _beneficiaryRepoMock.Setup(r => r.DeleteBeneficiaryAsync(beneficiaryId)).ReturnsAsync(true);

            var result = await _beneficiaryService.DeleteBeneficiaryAsync(beneficiaryId);

            Assert.IsTrue(result);
        }
    }
}
