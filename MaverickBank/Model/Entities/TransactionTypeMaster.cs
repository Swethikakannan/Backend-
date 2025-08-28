

//public class TransactionTypeMaster
//{
//    public int TransactionTypeId { get; set; }
//    public string TransactionTypeName { get; set; }
//}
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace MaverickBank.Model.Entities
{
    public class TransactionTypeMaster
    {
        [Key]
        public int TransactionTypeId { get; set; }

        [Required]
        public string TransactionTypeName { get; set; }

        public ICollection<Transactions> Transactions { get; set; }
    }
}
