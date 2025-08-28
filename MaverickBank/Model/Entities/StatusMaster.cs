
//public class StatusMaster
//{
//    public int StatusId { get; set; }
//    public string StatusName { get; set; }
//}

//using Models.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class StatusMaster
    {
        [Key]
        public int StatusId { get; set; }

        [Required]
        public string StatusName { get; set; }

        public ICollection<Account> Accounts { get; set; }
        public ICollection<Loan> Loans { get; set; }
        public ICollection<LoanApplication> LoanApplications { get; set; }
    }
}

