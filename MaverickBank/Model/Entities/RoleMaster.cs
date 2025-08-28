

//public class RoleMaster
//{
//    public int RoleId { get; set; }
//    public string RoleName { get; set; }
//}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class RoleMaster
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        public string RoleName { get; set; }

        public ICollection<UserMaster> Users { get; set; }
    }
}
