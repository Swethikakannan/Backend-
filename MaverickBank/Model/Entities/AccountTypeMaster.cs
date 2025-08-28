//public class AccountTypeMaster
//{
//    public int AccountTypeId { get; set; }
//    public string AccountTypeName { get; set; }
//}

//using Model.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class AccountTypeMaster
    {
        [Key]
        public int AccountTypeId { get; set; }

        [Required]
        public string AccountTypeName { get; set; }

        public ICollection<Account> Accounts { get; set; }
    }
}
