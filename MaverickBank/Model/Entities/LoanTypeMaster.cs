//public class LoanTypeMaster
//{
//    public int LoanTypeId { get; set; }
//    public string LoanTypeName { get; set; }
//    public decimal InterestRate { get; set; }
//    public int MaxTenureMonths { get; set; }
//}
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class LoanTypeMaster
    {
        [Key]
        public int LoanTypeId { get; set; }

        [Required]
        public string LoanTypeName { get; set; }
        [Required]
        public decimal InterestRate { get; set; }
        [Required]
        public int MaxTenureMonths { get; set; }
        [Required]
        public decimal MaxLoanAmount { get; set; }

        public ICollection<LoanApplication> LoanApplications { get; set; }
    }
}
