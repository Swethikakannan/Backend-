namespace MaverickBank.Model.DTOs
{
    public class EmployeeRequestDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public int BranchId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}