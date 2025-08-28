using Moq;
using NUnit.Framework;
using System.Threading.Tasks;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;

namespace MaverickBank.Tests.Services
{
    public class LoanServiceTests
    {
        private Mock<ILoanRepository> _loanRepoMock;
        private Mock<ICustomerProfileRepository> _customerRepoMock;
        private Mock<IAccountRepository> _accountRepoMock;
        private LoanService _loanService;
        private Mock<ITransactionRepository> _transactionRepoMock;
        private Mock<IAuditLogService> _auditLogServiceMock;

        [SetUp]
        public void Setup()
        {
            _loanRepoMock = new Mock<ILoanRepository>();
            _customerRepoMock = new Mock<ICustomerProfileRepository>();
            _accountRepoMock = new Mock<IAccountRepository>();
            _transactionRepoMock = new Mock<ITransactionRepository>();
            _auditLogServiceMock = new Mock<IAuditLogService>();
            _loanService = new LoanService(
                _loanRepoMock.Object,
                _customerRepoMock.Object,
                _accountRepoMock.Object,
                _transactionRepoMock.Object,
                _auditLogServiceMock.Object
            );
        }

        [Test]
        public async Task ApplyForLoanAsync_ValidRequest_ReturnsLoanApplicationResponse()
        {
            // Arrange
            var request = new LoanRequestDto
            {
                CustomerId = 1,
                LoanTypeId = 2,
                AppliedAmount = 10000,
                TenureMonths = 12,
                Purpose = "Education"
            };

            var mockCustomer = new CustomerProfile { CustomerId = 1, FullName = "John Doe" };
            var mockLoanApp = new LoanApplication
            {
                LoanAppId = 1,
                CustomerId = request.CustomerId,
                LoanTypeId = request.LoanTypeId,
                AppliedAmount = request.AppliedAmount,
                TenureMonths = request.TenureMonths,
                Purpose = request.Purpose,
                StatusId = 1
            };

            _customerRepoMock.Setup(repo => repo.GetCustomerByIdAsync(request.CustomerId))
    .ReturnsAsync(mockCustomer);

            _loanRepoMock.Setup(repo => repo.AddLoanApplicationAsync(It.IsAny<LoanApplication>()))
                .ReturnsAsync(mockLoanApp);

            // Act
            var result = await _loanService.ApplyForLoanAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.AreEqual(request.CustomerId, result.CustomerId);
            Assert.AreEqual(request.LoanTypeId, result.LoanTypeId);
            Assert.AreEqual(request.AppliedAmount, result.AppliedAmount);
            Assert.AreEqual("PENDING", result.Status);
        }
    }
}

