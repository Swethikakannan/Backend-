namespace MaverickBank.Model.DTOs
{
    public class CustomerProfileDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public int GenderId { get; set; }
        public DateTime Dob { get; set; }
        public string PhoneNumber { get; set; }
        public string AadharNumber { get; set; }
        public string PanNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
    }
}
