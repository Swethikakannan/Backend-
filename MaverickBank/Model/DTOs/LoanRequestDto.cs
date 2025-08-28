namespace MaverickBank.Model.DTOs
{
    public class LoanRequestDto
    {
        public int CustomerId { get; set; }
        public int LoanTypeId { get; set; }
        public decimal AppliedAmount { get; set; }
        public int TenureMonths { get; set; }
        public string Purpose { get; set; }
    }
}