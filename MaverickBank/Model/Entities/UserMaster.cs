using System.ComponentModel.DataAnnotations;
using System.Data;

namespace MaverickBank.Model.Entities
{
    public class UserMaster
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public int RoleId { get; set; }
        
        public bool IsActive { get; set; } = true;

        public RoleMaster Role { get; set; }
        public CustomerProfile CustomerProfile { get; set; }
        public Employee Employee { get; set; }
    }
}
