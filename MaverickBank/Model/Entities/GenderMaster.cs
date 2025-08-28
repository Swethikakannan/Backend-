//public class GenderMaster
//{
//    public int GenderId { get; set; }
//    public string Gender { get; set; }
//}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class GenderMaster
    {
        [Key]
        public int GenderId { get; set; }

        [Required]
        public string Gender { get; set; }

        public ICollection<CustomerProfile> Customers { get; set; }
    }
}
