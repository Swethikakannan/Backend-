namespace MaverickBank.Model.DTOs
{
    public class AuditLogRequestDto
    {
        public int UserId { get; set; }
        public string Action { get; set; }  // e.g., "Create Employee", "Approve Loan"
        public string Details { get; set; } // Additional info about the action
        public DateTime? LogTimestamp { get; set; }
    }
}
