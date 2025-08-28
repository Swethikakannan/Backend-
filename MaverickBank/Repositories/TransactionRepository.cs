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

namespace MaverickBank.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Transactions GetTransactionById(int id)
        {
            return _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefault(t => t.TransactionId == id);
        }

        public IEnumerable<Transactions> GetAllTransactions()
        {
            return _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .ToList();
        }

        public IEnumerable<Transactions> GetTransactionsByAccountId(int accountId)
        {
            return _context.Transactions
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .Include(t => t.TransactionType)
                .ToList();
        }
        public async Task<IEnumerable<Transactions>> GetTransactionsByAccountIdAsync(int accountId)
        {
            return await _context.Transactions
                .Include(t => t.TransactionType)
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderBy(t => t.TransactionDate)
                .ToListAsync();
        }
        public void AddTransaction(Transactions transaction)
        {
            _context.Transactions.Add(transaction);
        }
        public async Task<Transactions> AddTransactionAsync(Transactions transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }

        public async Task<TransactionResponseDto> Deposit(DepositDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null)
                throw new ResourceNotFoundException("Account not found.");

            account.Balance += dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.AccountId,
                TransactionTypeId = 1,
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new TransactionResponseDto
            {
                TransactionId = transaction.TransactionId,
                FromAccountId = transaction.FromAccountId,
                Amount = transaction.Amount,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.TransactionDate,
                TransactionType = "Deposit"
            };
        }

        public async Task<TransactionResponseDto> Withdraw(TransactionDto dto)
        {
            var account = await _context.Accounts.FindAsync(dto.AccountId);
            if (account == null)
                throw new ResourceNotFoundException("Account not found.");

            if (account.Balance < dto.Amount)
                throw new InvalidOperationAppException("Insufficient balance.");

            account.Balance -= dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.AccountId,
                TransactionTypeId = 2,
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new TransactionResponseDto
            {
                TransactionId = transaction.TransactionId,
                FromAccountId = transaction.FromAccountId,
                Amount = transaction.Amount,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.TransactionDate,
                TransactionType = "Withdrawal"
            };
        }

        public async Task<TransactionResponseDto> Transfer(TransferDto dto)
        {
            var fromAccount = await _context.Accounts.FindAsync(dto.FromAccountId);
            var toAccount = await _context.Accounts.FindAsync(dto.ToAccountId);

            if (fromAccount == null || toAccount == null)
                throw new ResourceNotFoundException("One or both accounts not found.");

            if (fromAccount.Balance < dto.Amount)
                throw new InvalidOperationAppException("Insufficient balance.");

            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            var transaction = new Transactions
            {
                FromAccountId = dto.FromAccountId,
                ToAccountId = dto.ToAccountId,
                TransactionTypeId = 3,
                Amount = dto.Amount,
                Remarks = dto.Remarks,
                TransactionDate = DateTime.Now
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return new TransactionResponseDto
            {
                TransactionId = transaction.TransactionId,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                Amount = transaction.Amount,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.TransactionDate,
                TransactionType = "Transfer"
            };

        }
        public async Task<PagedResult<Transactions>> GetTransactionsPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Transactions
                .Include(t => t.TransactionType)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .OrderByDescending(t => t.TransactionDate); // latest first

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Transactions>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

    }
}
