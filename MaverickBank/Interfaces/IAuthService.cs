using MaverickBank.Model.DTOs;

namespace MaverickBank.Interfaces
{
    public interface IAuthService
    {
        string Register(RegisterDto dto);
        LoginResponseDto Login(LoginDto dto);
    }
}
