using MaverickBank.Contexts;
using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaverickBank.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerProfileRepository _customerRepository;
        private readonly ApplicationDbContext _context;

        public AccountService(IAccountRepository accountRepository, ICustomerProfileRepository customerRepository, ApplicationDbContext context)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _context = context;
        }

        public AccountResponseDto CreateAccount(AccountCreateDto dto)
        {
            // 1. Check if customer exists
            var customer = _customerRepository.GetCustomerById(dto.CustomerId);
            if (customer == null)
                throw new ResourceNotFoundException($"Customer with ID {dto.CustomerId} not found.");

            var accountType = _context.AccountTypeMasters
    .FirstOrDefault(a => a.AccountTypeId == dto.AccountTypeId);
            if (accountType == null)
                throw new InvalidOperationException($"Account type with ID {dto.AccountTypeId} does not exist.");

            // 2. Validate initial deposit
            if (dto.InitialDeposit < 0)
                throw new InvalidOperationAppException("Initial deposit cannot be negative.");

            // 3. Check if duplicate account already exists for this customer, account type & branch
            var existingAccount = _context.Accounts
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .FirstOrDefault(a =>
                    a.CustomerId == dto.CustomerId &&
                    a.AccountTypeId == dto.AccountTypeId &&
                    a.BranchId == dto.BranchId &&
                    a.StatusId != 4); // status 4 = Closed

            if (existingAccount != null)
            {
                // ✅ Instead of throwing, return the existing account details with a friendly message
                return new AccountResponseDto
                {
                    AccountId = existingAccount.AccountId,
                    AccountNumber = existingAccount.AccountNumber,
                    Balance = existingAccount.Balance,
                    AccountTypeName = existingAccount.AccountType?.AccountTypeName ?? "N/A",
                    BranchName = existingAccount.Branch?.BranchName ?? "N/A",
                    Status = "Duplicate",
                    CreatedAt = existingAccount.CreatedAt,
                    Message = "Customer already has an account of this type in this branch."
                };
            }

            // 4. Generate unique account number
            var random = new Random();
            long accountNumber;
            do
            {
                accountNumber = long.Parse("1000" + random.Next(10000000, 99999999));
            } while (_context.Accounts.Any(a => a.AccountNumber == accountNumber));

            // 5. Create new account
            var account = new Account
            {
                CustomerId = dto.CustomerId,
                AccountTypeId = dto.AccountTypeId,
                BranchId = dto.BranchId,
                AccountNumber = accountNumber,
                Balance = dto.InitialDeposit,
                StatusId = 1, // Pending / Active status
                CreatedAt = DateTime.Now
            };

            _accountRepository.CreateAccount(account);
            _accountRepository.Save();

            // 6. Fetch saved account with related entities
            var savedAccount = _context.Accounts
                .Include(a => a.AccountType)
                .Include(a => a.Branch)
                .FirstOrDefault(a => a.AccountId == account.AccountId);

            return new AccountResponseDto
            {
                AccountId = savedAccount.AccountId,
                AccountNumber = savedAccount.AccountNumber,
                Balance = savedAccount.Balance,
                AccountTypeName = savedAccount.AccountType?.AccountTypeName ?? "N/A",
                BranchName = savedAccount.Branch?.BranchName ?? "N/A",
                Status = savedAccount.Status?.StatusName ?? "N/A",
                CreatedAt = savedAccount.CreatedAt,
                Message = "Account created successfully."
            };
        }

        public AccountResponseDto GetAccountById(int id)
        {
            var acc = _accountRepository.GetAccountById(id);
            if (acc == null) return null;

            return new AccountResponseDto
            {
                AccountId = acc.AccountId,
                AccountNumber = acc.AccountNumber,
                Balance = acc.Balance,
                AccountTypeName = acc.AccountType?.AccountTypeName ?? "N/A",
                BranchName = acc.Branch?.BranchName ?? "N/A",
                Status = acc.Status?.StatusName ?? "N/A",
                CreatedAt = acc.CreatedAt
            };
        }

        public IEnumerable<AccountResponseDto> GetAccountsByCustomerId(int customerId)
        {
            var accounts = _accountRepository.GetAccountsByCustomerId(customerId);
            return accounts.Select(acc => new AccountResponseDto
            {
                AccountId = acc.AccountId,
                AccountNumber = acc.AccountNumber,
                Balance = acc.Balance,
                AccountTypeName = acc.AccountType?.AccountTypeName ?? "N/A",
                BranchName = acc.Branch?.BranchName ?? "N/A",
                Status = acc.Status?.StatusName ?? "N/A",
                CreatedAt = acc.CreatedAt
            });
        }

        public bool CloseAccount(int id)
        {
            var acc = _accountRepository.GetAccountById(id);

            if (acc == null)
                throw new ResourceNotFoundException($"Account with ID {id} not found.");

            if (acc.StatusId == 4) // Already closed
                throw new InvalidOperationException($"Account with ID {id} is already closed.");

            acc.StatusId = 4; // Close it
            _accountRepository.UpdateAccount(acc);
            return _accountRepository.Save();
        }
    }
}
