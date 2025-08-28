using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.DTOs;

namespace MaverickBank.Interfaces
{
    public interface IAuditLogService
    {
        Task LogActionAsync(int userId, string action, string details);
        Task<IEnumerable<AuditLogResponseDto>> GetAllAsync();
        Task<IEnumerable<AuditLogResponseDto>> GetByUserIdAsync(int userId);
        Task<IEnumerable<AuditLogResponseDto>> GetByDateRangeAsync(DateTime start, DateTime end);
        Task LogActionAsync(AuditLogRequestDto auditLogRequestDto);
    }
}
