//public class BranchMaster
//{
//    public int BranchId { get; set; }
//    public string BranchName { get; set; }
//    public string IfscCode { get; set; }
//    public string Address { get; set; }
//}

//using Model.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class BranchMaster
    {
        [Key]
        public int BranchId { get; set; }

        [Required]
        public string BranchName { get; set; }

        [Required]
        [StringLength(11)]
        public string IfscCode { get; set; }

        public string Location { get; set; }

        public ICollection<Account> Accounts { get; set; }
        public ICollection<Employee> Employees { get; set; }
        public ICollection<Beneficiary> Beneficiaries { get; set; }
    }
}
