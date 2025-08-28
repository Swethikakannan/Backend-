using System.ComponentModel.DataAnnotations;

namespace MaverickBank.Model.DTOs
{
    public class DepositDto
    {
        [Required]
        public int AccountId { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        public string Remarks { get; set; }
    }
}
