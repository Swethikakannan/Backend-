
//public class CustomerProfile
//{
//    public int CustomerId { get; set; }
//    public int UserId { get; set; }
//    public string FullName { get; set; }
//    public int GenderId { get; set; }
//    public DateTime Dob { get; set; }

//    public int Age => DateTime.Now.Year - Dob.Year;

//    public string PhoneNumber { get; set; }
//    public string AadharNumber { get; set; }
//    public string PanNumber { get; set; }
//    public string Address { get; set; }

//    public UserMaster User { get; set; }
//    public GenderMaster Gender { get; set; }
//}

//using Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.Entities
{
    public class CustomerProfile
    {
        [Key]
        public int CustomerId { get; set; }

        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        public int GenderId { get; set; }

        public DateTime Dob { get; set; }

        public string PhoneNumber { get; set; }
        public string AadharNumber { get; set; }
        public string PanNumber { get; set; }
        public string Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public int Age => DateTime.Now.Year - Dob.Year;

        public UserMaster User { get; set; }
        public GenderMaster Gender { get; set; }

        public ICollection<Account> Accounts { get; set; }
        public ICollection<LoanApplication> LoanApplications { get; set; }
        public ICollection<Beneficiary> Beneficiaries { get; set; }
    }
}
