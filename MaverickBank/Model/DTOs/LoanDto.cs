namespace MaverickBank.Model.DTOs
{
    public class LoanDto
    {
        public int LoanAppId { get; set; }
        public decimal AppliedAmount { get; set; }
        public string Purpose { get; set; }
        public int StatusId { get; set; }
        public DateTime AppliedDate { get; set; }
    }
}
