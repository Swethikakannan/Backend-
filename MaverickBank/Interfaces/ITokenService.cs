using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(UserMaster user);
    }
}