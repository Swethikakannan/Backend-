namespace MaverickBank.Model.DTOs
{
    public class EmployeeResponseDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string BranchName { get; set; }
        public int BranchId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime JoinedDate { get; set; }
    }
}
