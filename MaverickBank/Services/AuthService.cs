
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using System.Security.Cryptography;
using System.Text;

namespace MaverickBank.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public string Register(RegisterDto dto)
        {
            
            var existingUser = _userRepository.GetUserByEmail(dto.Email);
            if (existingUser != null)
                return "Email already registered.";

            //  Hash the password
            var hashedPassword = HashPassword(dto.Password);

            //  Create a new user entity
            var user = new UserMaster
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                RoleId = dto.RoleId, 
                IsActive = true
            };

            // Save to database
            _userRepository.AddUser(user);
            _userRepository.Save();

            return "Registration successful!";

        }

        public LoginResponseDto Login(LoginDto dto)
        {
            //  Check if user exists
            var user = _userRepository.GetUserByEmail(dto.Email);
            
            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
                return null;

            //  Generate token
            var token = _tokenService.GenerateToken(user);

            return new LoginResponseDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                //Role = user.Role != null ? user.Role.RoleName : "User",
                //Role = user.Role?.RoleName ?? "User",
                Role = user.Role == null ? "ROLE IS NULL" : user.Role.RoleName,
                IsActive = user.IsActive
            };
        }

        //  Hash the password using SHA256
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        //  Verify the hashed password
        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            var hashOfInput = HashPassword(inputPassword);
            return hashOfInput == storedHash;
        }
    }
}
