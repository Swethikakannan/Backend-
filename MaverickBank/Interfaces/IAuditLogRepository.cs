using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface IAuditLogRepository
    {
        Task<AuditLog> AddAsync(AuditLog log);
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<IEnumerable<AuditLog>> GetByUserIdAsync(int userId);
        Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime start, DateTime end);
    }
}
