//using System.ComponentModel.DataAnnotations;

//namespace Models.Entities
//{
//    public class Account
//    {
//        [Key]
//        public int AccountId { get; set; }

//        public string AccountNumber { get; set; }

//        public decimal Balance { get; set; }

//        public int CustomerId { get; set; }
//        public Customer Customer { get; set; }

//        public int AccountTypeId { get; set; }
//        public AccountTypeMaster AccountType { get; set; }

//        public int BranchId { get; set; }
//        public BranchMaster Branch { get; set; }

//        public ICollection<TransactionTypeMaster> Transactions { get; set; }
//    }
//}

using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        public int CustomerId { get; set; }
        public int AccountTypeId { get; set; }
        public int BranchId { get; set; }

        [Required]
        public long AccountNumber { get; set; }

        public decimal Balance { get; set; } = 0;
        public int StatusId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public CustomerProfile Customer { get; set; }
        public AccountTypeMaster AccountType { get; set; }
        public BranchMaster Branch { get; set; }
        public StatusMaster Status { get; set; }
    }
}
