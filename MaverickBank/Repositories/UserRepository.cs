using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MaverickBank.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public UserMaster GetUserByEmail(string email)
        {
            return _context.UserMasters
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Email == email);
        }

        public UserMaster GetUserByUsername(string username)
        {
            return _context.UserMasters.FirstOrDefault(u => u.Username == username);
 
        }


        public void AddUser(UserMaster user)
        {
            _context.UserMasters.Add(user);
        }

        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
        public bool RoleExists(int roleId)
        {
            return _context.RoleMasters.Any(r => r.RoleId == roleId);
        }
    }
}
