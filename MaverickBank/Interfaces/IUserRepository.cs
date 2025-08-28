using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface IUserRepository
    {
        UserMaster GetUserByEmail(string email);
        UserMaster GetUserByUsername(string username);
        

        void AddUser(UserMaster user);
        bool Save();
    }
}
