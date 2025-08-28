using System;

namespace MaverickBank.Model.DTOs
{
    public class LoanDisbursementResponseDto
    {
        public int LoanId { get; set; }
        public int AccountId { get; set; }
        public decimal DisbursedAmount { get; set; }
        public DateTime DisbursedDate { get; set; }

        public string Status { get; set; }
    }
}