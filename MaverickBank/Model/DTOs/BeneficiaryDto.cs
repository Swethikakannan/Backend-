namespace MaverickBank.Model.DTOs
{
    public class BeneficiaryDto
    {
        public int BeneficiaryId { get; set; }
        public string BeneficiaryName { get; set; }
        public long BeneficiaryAccountNumber { get; set; }
        public string BankName { get; set; }
        public DateTime AddedDate { get; set; }
        public string IfscCode { get; set; }
    }
}
