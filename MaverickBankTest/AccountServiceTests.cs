//using MaverickBank.Contexts;
//using MaverickBank.Interfaces;
//using MaverickBank.Model.DTOs;
//using MaverickBank.Model.Entities;
//using MaverickBank.Services;
//using Microsoft.EntityFrameworkCore;
//using Moq;
//using NUnit.Framework;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace MaverickBank.Tests
//{
//    [TestFixture]
//    public class AccountServiceTests
//    {
//        private Mock<IAccountRepository> _accountRepoMock;
//        private Mock<ICustomerProfileRepository> _customerRepoMock;
//        private Mock<ApplicationDbContext> _contextMock;
//        private Mock<DbSet<Account>> _accountDbSetMock;
//        private List<Account> _accountList;
//        private List<AccountTypeMaster> _accountTypeList;
//        private List<BranchMaster> _branchList;
//        private List<StatusMaster> _statusList;
//        private AccountService _accountService;

//        [SetUp]
//        public void Setup()
//        {
//            _accountRepoMock = new Mock<IAccountRepository>();
//            _customerRepoMock = new Mock<ICustomerProfileRepository>();

//            // Setup test customer
//            var testCustomer = new CustomerProfile { CustomerId = 1, FullName = "Test Customer" };
//            _customerRepoMock.Setup(r => r.GetCustomerById(It.IsAny<int>())).Returns(testCustomer);

//            // Setup related master data lists
//            _accountTypeList = new List<AccountTypeMaster>
//            {
//                new AccountTypeMaster { AccountTypeId = 1, AccountTypeName = "Savings" }
//            };
//            _branchList = new List<BranchMaster>
//            {
//                new BranchMaster { BranchId = 1, BranchName = "Main" }
//            };
//            _statusList = new List<StatusMaster>
//            {
//                new StatusMaster { StatusId = 1, StatusName = "Pending" }
//            };

//            // Setup account list (empty at start)
//            _accountList = new List<Account>();

//            // Setup DbSet mocks for Accounts
//            var accountQueryable = _accountList.AsQueryable();
//            _accountDbSetMock = new Mock<DbSet<Account>>();
//            _accountDbSetMock.As<IQueryable<Account>>().Setup(m => m.Provider).Returns(accountQueryable.Provider);
//            _accountDbSetMock.As<IQueryable<Account>>().Setup(m => m.Expression).Returns(accountQueryable.Expression);
//            _accountDbSetMock.As<IQueryable<Account>>().Setup(m => m.ElementType).Returns(accountQueryable.ElementType);
//            _accountDbSetMock.As<IQueryable<Account>>().Setup(m => m.GetEnumerator()).Returns(accountQueryable.GetEnumerator());

//            // Mock ApplicationDbContext
//            _contextMock = new Mock<ApplicationDbContext>();

//            // Setup ApplicationDbContext.Accounts to return mocked DbSet
//            _contextMock.Setup(c => c.Accounts).Returns(_accountDbSetMock.Object);



//            // Setup account repository CreateAccount to add to _accountList and assign AccountId
//            _accountRepoMock.Setup(r => r.CreateAccount(It.IsAny<Account>()))
//                .Callback<Account>(acc =>
//                {
//                    acc.AccountId = 1; // fake db id assigned
//                    acc.AccountType = _accountTypeList.FirstOrDefault(at => at.AccountTypeId == acc.AccountTypeId);
//                    acc.Branch = _branchList.FirstOrDefault(br => br.BranchId == acc.BranchId);
//                    acc.Status = _statusList.FirstOrDefault(st => st.StatusId == acc.StatusId);
//                    _accountList.Add(acc);
//                });

//            // Setup Save to return true
//            _accountRepoMock.Setup(r => r.Save()).Returns(true);

//            _accountService = new AccountService(_accountRepoMock.Object, _customerRepoMock.Object, _contextMock.Object);
//        }

//        [Test]
//        public void CreateAccount_ShouldReturnAccountResponseDto_WhenValidInput()
//        {
//            // Arrange
//            var dto = new AccountCreateDto
//            {
//                CustomerId = 1,
//                AccountTypeId = 1,
//                BranchId = 1,
//                InitialDeposit = 500
//            };

//            // Act
//            var result = _accountService.CreateAccount(dto);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual("Savings", result.AccountTypeName);
//            Assert.AreEqual("Main", result.BranchName);
//            Assert.AreEqual("Pending", result.Status);
//            Assert.Greater(result.AccountNumber, 0);
//            _accountRepoMock.Verify(r => r.CreateAccount(It.IsAny<Account>()), Times.Once);
//            _accountRepoMock.Verify(r => r.Save(), Times.Once);
//        }
//    }
//}
