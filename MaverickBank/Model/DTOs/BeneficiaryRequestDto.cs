using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.DTOs
{
    public class BeneficiaryRequestDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public string BeneficiaryName { get; set; }

        [Required]
        public long BeneficiaryAccountNumber { get; set; }

        [Required]
        public string BankName { get; set; }

        [Required]
        public int BranchId { get; set; }

        [Required]
        public string IfscCode { get; set; }
    }
}