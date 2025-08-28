using System;

namespace MaverickBank.Model.DTOs
{
    public class BeneficiaryResponseDto
    {
        public int CustomerId { get; set; }
        public int BeneficiaryId { get; set; }
        public string BeneficiaryName { get; set; }
        public long BeneficiaryAccountNumber { get; set; }
        public string BankName { get; set; }
        public string IfscCode { get; set; }
        public string BranchName { get; set; }
        public DateTime AddedDate { get; set; }
    }
}