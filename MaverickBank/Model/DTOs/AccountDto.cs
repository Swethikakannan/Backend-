namespace MaverickBank.Model.DTOs
{
    public class AccountDto
    {
        public int AccountId { get; set; }
        public decimal Balance { get; set; }
        public int AccountTypeId { get; set; }
        public int BranchId { get; set; }
        public long AccountNumber { get; set; }
        public int StatusId { get; set; }
    }
}
