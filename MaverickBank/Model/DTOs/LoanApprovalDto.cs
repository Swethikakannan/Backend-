using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.DTOs
{
    public class LoanApprovalDto
    {

        public int LoanAppId { get; set; }
        [Required]
        public int ApprovedByEmployeeId { get; set; }
        [Required]
        public bool IsApproved { get; set; }
        [Required]
        public int AccountId { get; set; }
    }
}
