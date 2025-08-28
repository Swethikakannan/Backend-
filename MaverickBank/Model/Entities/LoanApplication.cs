//using MaverickBankAPI.Models.Entities;

//public class LoanApplication
//{
//    public int LoanAppId { get; set; }
//    public int CustomerId { get; set; }
//    public int LoanTypeId { get; set; }

//    public decimal AppliedAmount { get; set; }
//    public int TenureMonths { get; set; }
//    public string Purpose { get; set; }

//    public int StatusId { get; set; }
//    public DateTime AppliedDate { get; set; } = DateTime.Now;

//    public CustomerProfile Customer { get; set; }
//    public LoanTypeMaster LoanType { get; set; }
//    public StatusMaster Status { get; set; }
//}


using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class LoanApplication
    {
        [Key]
        public int LoanAppId { get; set; }

        public int CustomerId { get; set; }
        public int LoanTypeId { get; set; }

        public decimal AppliedAmount { get; set; }
        public int TenureMonths { get; set; }

        public string Purpose { get; set; }
        public int StatusId { get; set; }

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        public CustomerProfile Customer { get; set; }
        public LoanTypeMaster LoanType { get; set; }
       
        public StatusMaster Status { get; set; }
    }
}



