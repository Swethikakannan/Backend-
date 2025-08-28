using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Tests
{
    [TestFixture]
    public class AuditLogServiceTests
    {
        private Mock<IAuditLogRepository> _repoMock;
        private AuditLogService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IAuditLogRepository>();
            _service = new AuditLogService(_repoMock.Object);
        }

        [Test]
        public async Task LogActionAsync_WithParams_CallsAddAsync()
        {
            await _service.LogActionAsync(1, "Action", "Details");

            _repoMock.Verify(r => r.AddAsync(It.IsAny<AuditLog>()), Times.Once);
        }

        [Test]
        public async Task LogActionAsync_WithDto_CallsAddAsync()
        {
            var dto = new AuditLogRequestDto { UserId = 1, Action = "Action", Details = "Details" };

            await _service.LogActionAsync(dto);

            _repoMock.Verify(r => r.AddAsync(It.IsAny<AuditLog>()), Times.Once);
        }

        [Test]
        public async Task GetAllAsync_ReturnsMappedList()
        {
            var logs = new List<AuditLog>
            {
                new AuditLog { AuditId = 1, UserId = 1, User = null, Action = "A1", Details = "D1" }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(logs);

            var result = await _service.GetAllAsync();

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Unknown", result.First().Username);
        }

        [Test]
        public async Task GetByUserIdAsync_ReturnsMappedList()
        {
            var logs = new List<AuditLog>
            {
                new AuditLog { AuditId = 2, UserId = 2, User = null, Action = "A2", Details = "D2" }
            };

            _repoMock.Setup(r => r.GetByUserIdAsync(2)).ReturnsAsync(logs);

            var result = await _service.GetByUserIdAsync(2);

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual(2, result.First().UserId);
        }

        [Test]
        public async Task GetByDateRangeAsync_ReturnsMappedList()
        {
            var logs = new List<AuditLog>
            {
                new AuditLog { AuditId = 3, UserId = 3, User = null, Action = "A3", Details = "D3" }
            };

            _repoMock.Setup(r => r.GetByDateRangeAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(logs);

            var result = await _service.GetByDateRangeAsync(DateTime.Now.AddDays(-1), DateTime.Now);

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual(3, result.First().UserId);
        }
    }
}
