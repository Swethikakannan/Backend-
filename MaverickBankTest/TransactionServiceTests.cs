using System;
using System.Threading.Tasks;
using MaverickBank.Contexts;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace MaverickBank.Tests
{
    public class TransactionServiceTests
    {
        private ApplicationDbContext _context;
        private TransactionService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + Guid.NewGuid())
                .Options;

            _context = new ApplicationDbContext(options);
            _service = new TransactionService(_context);

            _context.Accounts.Add(new Account
            {
                AccountId = 7,
                AccountNumber = long.Parse("100089266261"),
                Balance = 1000
            });

            _context.TransactionTypeMasters.AddRange(new[]
{
    new TransactionTypeMaster { TransactionTypeId = 1, TransactionTypeName = "Deposit" },
    new TransactionTypeMaster { TransactionTypeId = 2, TransactionTypeName = "Withdrawal" },
    new TransactionTypeMaster { TransactionTypeId = 3, TransactionTypeName = "Transfer" }
});




            _context.SaveChanges();
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task DepositAsync_ShouldIncreaseBalanceAndCreateTransaction()
        {
            var depositDto = new DepositDto
            {
                AccountId = 7,
                Amount = 500,
                Remarks = "Test deposit"
            };

            var result = await _service.DepositAsync(depositDto);

            var updatedAccount = await _context.Accounts.FindAsync(7);
            Assert.AreEqual(1500, updatedAccount.Balance);

            Assert.IsNotNull(result);
            Assert.AreEqual("100089266261", result.FromAccountNumber);
            Assert.AreEqual(500, result.Amount);
            Assert.AreEqual("Test deposit", result.Remarks);
            Assert.AreEqual("Deposit", result.TransactionType);
        }
    }
}

