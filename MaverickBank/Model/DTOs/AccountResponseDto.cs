namespace MaverickBank.Model.DTOs
{
    public class AccountResponseDto
    {
        public int AccountId { get; set; }
        public long AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string AccountTypeName { get; set; }
        public string BranchName { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Message { get; set; }
    }
}
