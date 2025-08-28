using MaverickBank.Model.DTOs;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface ITransactionService
    {
        Task<TransactionResponseDto> DepositAsync(DepositDto dto);
        Task<TransactionResponseDto> WithdrawAsync(TransactionDto dto);
        Task<TransactionResponseDto> TransferAsync(TransferDto dto);

        Task<IEnumerable<TransactionResponseDto>> GetTransactionsByAccountId(int accountId);
        Task<TransactionResponseDto> GetTransactionById(int transactionId);
        Task<IEnumerable<TransactionResponseDto>> GetAllTransactions();
        Task<PagedResult<TransactionResponseDto>> GetTransactionsPagedAsync(int pageNumber, int pageSize);
    }
}

