using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _repository;

        public AuditLogService(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        // Existing quick logging method
        public async Task LogActionAsync(int userId, string action, string details)
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                LogTimestamp = DateTime.Now
            };

            await _repository.AddAsync(log);
        }

        // New DTO-based logging method
        public async Task LogActionAsync(AuditLogRequestDto auditLogRequestDto)
        {
            var log = new AuditLog
            {
                UserId = auditLogRequestDto.UserId,
                Action = auditLogRequestDto.Action,
                Details = auditLogRequestDto.Details,
                LogTimestamp = auditLogRequestDto.LogTimestamp.GetValueOrDefault(DateTime.Now)


            };

            await _repository.AddAsync(log);
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetAllAsync()
        {
            var logs = await _repository.GetAllAsync();
            return logs.Select(l => new AuditLogResponseDto
            {
                AuditId = l.AuditId,
                UserId = l.UserId,
                Username = l.User?.Username ?? "Unknown",
                Action = l.Action,
                Details = l.Details,
                
            });
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetByUserIdAsync(int userId)
        {
            var logs = await _repository.GetByUserIdAsync(userId);
            return logs.Select(l => new AuditLogResponseDto
            {
                AuditId = l.AuditId,
                UserId = l.UserId,
                Username = l.User?.Username ?? "Unknown",
                Action = l.Action,
                Details = l.Details,
                LogTimestamp = l.LogTimestamp
            });
        }

        public async Task<IEnumerable<AuditLogResponseDto>> GetByDateRangeAsync(DateTime start, DateTime end)
        {
            var logs = await _repository.GetByDateRangeAsync(start, end);
            return logs.Select(l => new AuditLogResponseDto
            {
                AuditId = l.AuditId,
                UserId = l.UserId,
                Username = l.User?.Username ?? "Unknown",
                Action = l.Action,
                Details = l.Details,
                LogTimestamp = l.LogTimestamp
            });
        }
    }
}
