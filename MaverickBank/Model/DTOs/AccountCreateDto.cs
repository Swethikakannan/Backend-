namespace MaverickBank.Model.DTOs
{
    public class AccountCreateDto
    {
        public int CustomerId { get; set; }
        public int AccountTypeId { get; set; }
        public int BranchId { get; set; }
        public decimal InitialDeposit { get; set; }
    }
}

