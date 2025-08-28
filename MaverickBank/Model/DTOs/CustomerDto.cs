using System.Collections.Generic;
namespace MaverickBank.Model.DTOs

{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public List<AccountDto> Accounts { get; set; }
        public List<LoanDto> LoanApplications { get; set; }
        public List<BeneficiaryDto> Beneficiaries { get; set; }
    }
}

