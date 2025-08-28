namespace MaverickBank.Model.DTOs
{
    public class CustomerProfileResponseDto
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
    }
}
