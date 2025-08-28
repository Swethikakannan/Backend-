using MaverickBank.Contexts;
using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TransactionResponseDto> DepositAsync(DepositDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null) throw new NotFoundException("Account not found.");

            account.Balance += dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.AccountId,
                TransactionTypeId = 1, // Deposit
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now,
                BalanceAfterTransaction = account.Balance
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Fetch with related data
            var savedTransaction = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == transaction.TransactionId);

            return ToResponse(savedTransaction);
        }

        public async Task<TransactionResponseDto> WithdrawAsync(TransactionDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null) throw new NotFoundException("Account not found.");
            if (account.Balance < dto.Amount) throw new InvalidOperationAppException("Insufficient funds.");

            account.Balance -= dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.AccountId,
                TransactionTypeId = 2, // Withdraw
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now,
                BalanceAfterTransaction = account.Balance
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            var savedTransaction = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == transaction.TransactionId);

            return ToResponse(savedTransaction);
        }

        public async Task<TransactionResponseDto> TransferAsync(TransferDto dto)
        {
            var fromAccount = await _context.Accounts.FindAsync(dto.FromAccountId);
            var toAccount = await _context.Accounts.FindAsync(dto.ToAccountId);

            if (fromAccount == null || toAccount == null)
                throw new NotFoundException("From or To account not found.");

            if (fromAccount.Balance < dto.Amount)
                throw new InvalidOperationAppException("Insufficient balance for transfer.");

            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.FromAccountId,
                ToAccountId = dto.ToAccountId,
                TransactionTypeId = 3, // Transfer
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now,
                
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            var savedTransaction = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == transaction.TransactionId);

            return ToResponse(savedTransaction);
        }

        public async Task<IEnumerable<TransactionResponseDto>> GetTransactionsByAccountId(int accountId)
        {
            var transactions = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .ToListAsync();

            return transactions.Select(ToResponse);
        }

        public async Task<TransactionResponseDto> GetTransactionById(int transactionId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null)
                throw new NotFoundException("Transaction not found.");

            return ToResponse(transaction);
        }

        public async Task<IEnumerable<TransactionResponseDto>> GetAllTransactions()
        {
            var transactions = await _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .ToListAsync();

            return transactions.Select(ToResponse);
        }

        private TransactionResponseDto ToResponse(Transactions t)
        {
            return new TransactionResponseDto
            {
                TransactionId = t.TransactionId,
                FromAccountId = t.FromAccountId,
                FromAccountNumber = t.FromAccount?.AccountNumber.ToString(),
                ToAccountNumber = t.ToAccount?.AccountNumber.ToString(),
                TransactionType = t.TransactionType?.TransactionTypeName,
                Amount = t.Amount,
                Remarks = t.Remarks,
                TransactionDate = t.TransactionDate
            };
        }
        public async Task<PagedResult<TransactionResponseDto>> GetTransactionsPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .OrderByDescending(t => t.TransactionDate);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtoItems = items.Select(t => new TransactionResponseDto
            {
                TransactionId = t.TransactionId,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
                FromAccountNumber = t.FromAccount?.AccountNumber.ToString(),
                ToAccountNumber = t.ToAccount?.AccountNumber.ToString(),
                TransactionType = t.TransactionType?.TransactionTypeName,
                Amount = t.Amount,
                Remarks = t.Remarks,
                TransactionDate = t.TransactionDate,
                BalanceAfterTransaction = (int)t.BalanceAfterTransaction
            });

            return new PagedResult<TransactionResponseDto>
            {
                Items = dtoItems,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }


    }
}
