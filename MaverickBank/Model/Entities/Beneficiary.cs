using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class Beneficiary
    {
        [Key]
        public int BeneficiaryId { get; set; }

        public int CustomerId { get; set; }

        public string BeneficiaryName { get; set; }
        public long BeneficiaryAccountNumber { get; set; }

        public string BankName { get; set; }
        public int BranchId { get; set; }

        public string IfscCode { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

        public CustomerProfile Customer { get; set; }
        public BranchMaster Branch { get; set; }

    }
}
