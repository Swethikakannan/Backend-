//using MaverickBankAPI.Models.Entities;

//public class AuditLog
//{
//    public int AuditId { get; set; }
//    public int UserId { get; set; }

//    public string Action { get; set; }
//    public string Details { get; set; }

//    public DateTime LogTimestamp { get; set; } = DateTime.Now;

//    public UserMaster User { get; set; }
//}
using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class AuditLog
    {
        [Key]
        public int AuditId { get; set; }

        public int UserId { get; set; }

        public string Action { get; set; }
        public string Details { get; set; }

        public DateTime? LogTimestamp { get; set; } = DateTime.Now;

        public UserMaster User { get; set; }
    }
}
