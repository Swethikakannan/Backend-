//using MaverickBankAPI.Models.Entities;

//public class Employee
//{
//    public int EmployeeId { get; set; }
//    public int UserId { get; set; }
//    public string FullName { get; set; }

//    public int BranchId { get; set; }
//    public string Email { get; set; }
//    public string PhoneNumber { get; set; }

//    public DateTime JoinedDate { get; set; }

//    public UserMaster User { get; set; }
//    public BranchMaster Branch { get; set; }
//}


using System;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public int UserId { get; set; }
        public string FullName { get; set; }

        public int BranchId { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public DateTime JoinedDate { get; set; }

        public UserMaster User { get; set; }
        public BranchMaster Branch { get; set; }
  
    }
}
