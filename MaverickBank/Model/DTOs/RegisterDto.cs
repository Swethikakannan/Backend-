namespace MaverickBank.Model.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; } // e.g. 2 = Customer, 3 = Employee
    }
}
