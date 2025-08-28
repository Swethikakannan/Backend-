using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface ITransactionRepository
    {
        // Basic CRUD operations
        Transactions GetTransactionById(int id);
        IEnumerable<Transactions> GetAllTransactions();
        IEnumerable<Transactions> GetTransactionsByAccountId(int accountId);
        Task<IEnumerable<Transactions>> GetTransactionsByAccountIdAsync(int accountId);

        void AddTransaction(Transactions transaction);
        Task<Transactions> AddTransactionAsync(Transactions transaction);
        Task<PagedResult<Transactions>> GetTransactionsPagedAsync(int pageNumber, int pageSize);


        bool Save();

        // Transaction operations
        Task<TransactionResponseDto> Deposit(DepositDto dto);
        Task<TransactionResponseDto> Withdraw(TransactionDto dto);
        Task<TransactionResponseDto> Transfer(TransferDto dto);
    }
}
