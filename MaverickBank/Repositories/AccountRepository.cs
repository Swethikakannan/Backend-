using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace MaverickBank.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void CreateAccount(Account account)
        {
            _context.Accounts.Add(account);
        }

        public Account GetAccountById(int id)
        {
            return _context.Accounts
    .Include(a => a.AccountType)
    .Include(a => a.Branch)
    .Include(a => a.Status)
    .FirstOrDefault(a => a.AccountId == id);

        }

        public async Task<Account> GetAccountByIdAsync(int accountId)
        {
            return await _context.Accounts
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .FirstOrDefaultAsync(a => a.AccountId == accountId);
        }

        public IEnumerable<Account> GetAccountsByCustomerId(int customerId)
        {
            return _context.Accounts
         .Include(a => a.AccountType)
         .Include(a => a.Branch)
         .Include(a => a.Status)
         .Where(a => a.CustomerId == customerId)
         .ToList();
        }

        public void UpdateAccount(Account account)
        {
            _context.Accounts.Update(account);
        }

        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}
