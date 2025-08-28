using System;

namespace MaverickBank.Model.DTOs
{
    public class AuditLogResponseDto
    {
        public int AuditId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } // From UserMaster
        public string Action { get; set; }
        public string Details { get; set; }
        public DateTime? LogTimestamp { get; set; }
    }
}
