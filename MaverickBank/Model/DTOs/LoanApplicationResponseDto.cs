using System;

namespace MaverickBank.Model.DTOs
{
    public class LoanApplicationResponseDto
    {
        public int LoanAppId { get; set; }
        public int CustomerId { get; set; }
        public int LoanTypeId { get; set; }
        public string CustomerName { get; set; }

        public string LoanTypeName { get; set; }
        public decimal AppliedAmount { get; set; }
        public int TenureMonths { get; set; }

        public string Purpose { get; set; }
        public string Status { get; set; }
        public DateTime AppliedDate { get; set; }
    }
}