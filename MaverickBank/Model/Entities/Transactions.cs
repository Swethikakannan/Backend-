//using MaverickBankAPI.Models.Entities;

//public class Transactions
//{
//    public int TransactionId { get; set; }

//    public int FromAccountId { get; set; }
//    public int? ToAccountId { get; set; }

//    public int TransactionTypeId { get; set; }
//    public decimal Amount { get; set; }
//    public string Remarks { get; set; }

//    public DateTime TransactionDate { get; set; } = DateTime.Now;

//    public Account FromAccount { get; set; }
//    public Account ToAccount { get; set; }
//    public TransactionTypeMaster TransactionType { get; set; }
//}



using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class Transactions
    {
        [Key]
        public int TransactionId { get; set; }

        public int FromAccountId { get; set; }
        public int? ToAccountId { get; set; }

        public int TransactionTypeId { get; set; }

        public decimal Amount { get; set; }
        public string Remarks { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public Account FromAccount { get; set; }
        public Account ToAccount { get; set; }
        public TransactionTypeMaster TransactionType { get; set; }
        public decimal BalanceAfterTransaction { get; set; }
    }
}
