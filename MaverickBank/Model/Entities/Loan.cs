//using MaverickBankAPI.Models.Entities;

//public class Loan
//{
//    public int LoanId { get; set; }
//    public int LoanAppId { get; set; }
//    public int AccountId { get; set; }

//    public decimal DisbursedAmount { get; set; }
//    public DateTime DisbursedDate { get; set; } = DateTime.Now;

//    public int StatusId { get; set; }

//    public LoanApplication LoanApplication { get; set; }
//    public Account Account { get; set; }
//    public StatusMaster Status { get; set; }
//}

using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        public int LoanAppId { get; set; }
        public int AccountId { get; set; }

        public decimal DisbursedAmount { get; set; }

        public DateTime DisbursedDate { get; set; } = DateTime.Now;

        public int StatusId { get; set; }

        public LoanApplication LoanApplication { get; set; }
        public Account Account { get; set; }
        public StatusMaster Status { get; set; }
    }
}
