using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface IAccountRepository
    {
        void CreateAccount(Account account);
        Account GetAccountById(int id);
       
        IEnumerable<Account> GetAccountsByCustomerId(int customerId);
        Task<Account> GetAccountByIdAsync(int accountId);
        void UpdateAccount(Account account);
        bool Save();
    }
}

