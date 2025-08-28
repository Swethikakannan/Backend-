//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using MaverickBank.Exceptions;
//using MaverickBank.Interfaces;
//using MaverickBank.Model.DTOs;
//using MaverickBank.Model.Entities;

//namespace MaverickBank.Services
//{
//    public class LoanService : ILoanService
//    {
//        private readonly ILoanRepository _loanRepository;
//        private readonly ICustomerProfileRepository _customerRepository;
//        private readonly IAccountRepository _accountRepository;

//        public LoanService(ILoanRepository loanRepository, ICustomerProfileRepository customerRepository, IAccountRepository accountRepository)
//        {
//            _loanRepository = loanRepository;
//            _customerRepository = customerRepository;
//            _accountRepository = accountRepository;
//        }

//        public async Task<LoanApplicationResponseDto> ApplyForLoanAsync(LoanRequestDto request)
//        {
//            var customer = _customerRepository.GetCustomerById(request.CustomerId);
//            if (customer == null)
//                throw new NotFoundException("Customer not found.");

//            var loanApp = new LoanApplication
//            {
//                CustomerId = request.CustomerId,
//                LoanTypeId = request.LoanTypeId,
//                AppliedAmount = request.AppliedAmount,
//                TenureMonths = request.TenureMonths,
//                Purpose = request.Purpose,
//                StatusId = 1 // PENDING
//            };

//            var savedApp = await _loanRepository.AddLoanApplicationAsync(loanApp);

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = savedApp.LoanAppId,
//                CustomerId = savedApp.CustomerId,
//                LoanTypeId = savedApp.LoanTypeId,
//                AppliedAmount = savedApp.AppliedAmount,
//                TenureMonths = savedApp.TenureMonths,
//                Purpose = savedApp.Purpose,
//                Status = "PENDING"
//            };
//        }

//        public async Task<LoanDisbursementResponseDto> ApproveLoanAsync(LoanApprovalDto dto)
//        {
//            var application = await _loanRepository.GetLoanApplicationByIdAsync(dto.LoanAppId);
//            if (application == null)
//                throw new NotFoundException("Loan application not found.");

//            if (dto.IsApproved)
//            {
//                application.StatusId = 2; // APPROVED

//                var loan = new Loan
//                {
//                    LoanAppId = application.LoanAppId,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = application.AppliedAmount,
//                    StatusId = 2
//                };

//                var savedLoan = await _loanRepository.AddLoanAsync(loan);

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = savedLoan.LoanId,
//                    AccountId = savedLoan.AccountId,
//                    DisbursedAmount = savedLoan.DisbursedAmount,
//                    Status = "APPROVED"
//                };
//            }
//            else
//            {
//                application.StatusId = 3; // REJECTED

//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = 0,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = 0,
//                    Status = "REJECTED"
//                };
//            }
//        }

//        public async Task<IEnumerable<LoanApplicationResponseDto>> GetAllLoanApplicationsAsync()
//        {
//            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
//            return apps.Select(app => new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                LoanTypeId = app.LoanTypeId,
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN"
//            });
//        }

//        public async Task<LoanApplicationResponseDto> GetLoanApplicationByIdAsync(int loanAppId)
//        {
//            var app = await _loanRepository.GetLoanApplicationByIdAsync(loanAppId);
//            if (app == null)
//                throw new NotFoundException("Loan application not found.");

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                LoanTypeId = app.LoanTypeId,
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN"
//            };
//        }

//        public async Task<IEnumerable<LoanDisbursementResponseDto>> GetAllDisbursedLoansAsync()
//        {
//            var loans = await _loanRepository.GetAllLoansAsync();
//            return loans.Select(l => new LoanDisbursementResponseDto
//            {
//                LoanId = l.LoanId,
//                AccountId = l.AccountId,
//                DisbursedAmount = l.DisbursedAmount,
//                Status = l.Status?.StatusName ?? "UNKNOWN"
//            });
//        }
//    }
//}
//----------------------------------------------------------
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using MaverickBank.Exceptions;
//using MaverickBank.Interfaces;
//using MaverickBank.Model.DTOs;
//using MaverickBank.Model.Entities;

//namespace MaverickBank.Services
//{
//    public class LoanService : ILoanService
//    {
//        private readonly ILoanRepository _loanRepository;
//        private readonly ICustomerProfileRepository _customerRepository;
//        private readonly IAccountRepository _accountRepository;

//        public LoanService(
//            ILoanRepository loanRepository,
//            ICustomerProfileRepository customerRepository,
//            IAccountRepository accountRepository)
//        {
//            _loanRepository = loanRepository;
//            _customerRepository = customerRepository;
//            _accountRepository = accountRepository;
//        }

//        // 1️⃣ Apply for a loan
//        public async Task<LoanApplicationResponseDto> ApplyForLoanAsync(LoanRequestDto request)
//        {
//            var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId);
//            if (customer == null)
//                throw new NotFoundException("Customer not found.");

//            var loanApp = new LoanApplication
//            {
//                CustomerId = request.CustomerId,
//                LoanTypeId = request.LoanTypeId,
//                AppliedAmount = request.AppliedAmount,
//                TenureMonths = request.TenureMonths,
//                Purpose = request.Purpose,
//                StatusId = 1, // PENDING
//                AppliedDate = DateTime.Now
//            };

//            var savedApp = await _loanRepository.AddLoanApplicationAsync(loanApp);

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = savedApp.LoanAppId,
//                CustomerId = customer.CustomerId,
//                CustomerName = savedApp.Customer?.FullName,

//                LoanTypeId = savedApp.LoanTypeId,
//                LoanTypeName = savedApp.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = savedApp.AppliedAmount,
//                TenureMonths = savedApp.TenureMonths,
//                Purpose = savedApp.Purpose,
//                Status = "PENDING",
//                AppliedDate = savedApp.AppliedDate
//            };
//        }

//        // 2️⃣ Approve or Reject a loan
//        public async Task<LoanDisbursementResponseDto> ApproveLoanAsync(LoanApprovalDto dto)
//        {
//            var application = await _loanRepository.GetLoanApplicationByIdAsync(dto.LoanAppId);
//            if (application == null)
//                throw new NotFoundException("Loan application not found.");

//            if (dto.IsApproved)
//            {
//                application.StatusId = 2; // APPROVED
//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                var loan = new Loan
//                {
//                    LoanAppId = application.LoanAppId,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = application.AppliedAmount,
//                    DisbursedDate = DateTime.Now,
//                    StatusId = 2 // APPROVED
//                };

//                var savedLoan = await _loanRepository.AddLoanAsync(loan);

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = savedLoan.LoanId,
//                    AccountId = savedLoan.AccountId,
//                    DisbursedAmount = savedLoan.DisbursedAmount,
//                    Status = savedLoan.Status?.StatusName ?? "APPROVED"
//                };
//            }
//            else
//            {
//                application.StatusId = 3; // REJECTED
//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = 0,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = 0,
//                    Status = "REJECTED"
//                };
//            }
//        }

//        // 3️⃣ Get all loan applications
//        public async Task<IEnumerable<LoanApplicationResponseDto>> GetAllLoanApplicationsAsync()
//        {
//            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
//            return apps.Select(app => new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                CustomerName = app.Customer?.FullName,

//                LoanTypeId = app.LoanTypeId,
//                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN",
//                AppliedDate = app.AppliedDate
//            });
//        }

//        // 4️⃣ Get one loan application by ID
//        public async Task<LoanApplicationResponseDto> GetLoanApplicationByIdAsync(int loanAppId)
//        {
//            var app = await _loanRepository.GetLoanApplicationByIdAsync(loanAppId);
//            if (app == null)
//                throw new NotFoundException("Loan application not found.");

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                CustomerName = app.Customer?.FullName,

//                LoanTypeId = app.LoanTypeId,
//                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN",
//                AppliedDate = app.AppliedDate
//            };
//        }

//        // 5️⃣ Get all disbursed loans
//        public async Task<IEnumerable<LoanDisbursementResponseDto>> GetAllDisbursedLoansAsync()
//        {
//            var loans = await _loanRepository.GetAllLoansAsync();
//            return loans.Select(l => new LoanDisbursementResponseDto
//            {
//                LoanId = l.LoanId,
//                AccountId = l.AccountId,
//                DisbursedAmount = l.DisbursedAmount,
//                Status = l.Status?.StatusName ?? "UNKNOWN"
//            });
//        }
//    }
//}
//--------------------------------------------------------------------------------------
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using MaverickBank.Exceptions;
//using MaverickBank.Interfaces;
//using MaverickBank.Model.DTOs;
//using MaverickBank.Model.Entities;

//namespace MaverickBank.Services
//{
//    public class LoanService : ILoanService
//    {
//        private readonly ILoanRepository _loanRepository;
//        private readonly ICustomerProfileRepository _customerRepository;
//        private readonly IAccountRepository _accountRepository;
//        private readonly ITransactionRepository _transactionRepository;
//        private readonly IAuditLogService _auditLogService;

//        public LoanService(
//            ILoanRepository loanRepository,
//            ICustomerProfileRepository customerRepository,
//            IAccountRepository accountRepository,
//            ITransactionRepository transactionRepository,
//            IAuditLogService auditLogService)
//        {
//            _loanRepository = loanRepository;
//            _customerRepository = customerRepository;
//            _accountRepository = accountRepository;
//            _transactionRepository = transactionRepository;
//            _auditLogService = auditLogService;
//        }

//        // 1️⃣ Apply for a Loan
//        public async Task<LoanApplicationResponseDto> ApplyForLoanAsync(LoanRequestDto request)
//        {
//            var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId);
//            if (customer == null)
//                throw new NotFoundException("Customer not found.");

//            var loanApp = new LoanApplication
//            {
//                CustomerId = request.CustomerId,
//                LoanTypeId = request.LoanTypeId,
//                AppliedAmount = request.AppliedAmount,
//                TenureMonths = request.TenureMonths,
//                Purpose = request.Purpose,
//                StatusId = 1, // PENDING
//                AppliedDate = DateTime.Now
//            };

//            var savedApp = await _loanRepository.AddLoanApplicationAsync(loanApp);

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = savedApp.LoanAppId,
//                CustomerId = customer.CustomerId,
//                CustomerName = customer.FullName,
//                LoanTypeId = savedApp.LoanTypeId,
//                LoanTypeName = savedApp.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = savedApp.AppliedAmount,
//                TenureMonths = savedApp.TenureMonths,
//                Purpose = savedApp.Purpose,
//                Status = "PENDING",
//                AppliedDate = savedApp.AppliedDate
//            };
//        }

//        // 2️⃣ Approve or Reject a Loan (with eligibility check)
//        public async Task<LoanDisbursementResponseDto> ApproveLoanAsync(LoanApprovalDto dto)
//        {
//            var application = await _loanRepository.GetLoanApplicationByIdAsync(dto.LoanAppId);
//            if (application == null)
//                throw new NotFoundException("Loan application not found.");

//            var account = await _accountRepository.GetAccountByIdAsync(dto.AccountId);
//            if (account == null)
//                throw new NotFoundException("Account not found for disbursement.");

//            // Run eligibility checks
//            var creditScore = await CalculateCreditScoreAsync(account.AccountId);
//            var balanceTrend = await CalculateBalanceTrendAsync(account.AccountId);

//            if (creditScore < 600 || balanceTrend < 0)
//            {
//                application.StatusId = 3; // REJECTED
//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                await _auditLogService.LogActionAsync(new AuditLogRequestDto
//                {
//                    UserId = application.Customer?.UserId ?? 0,
//                    Action = "Loan Rejected",
//                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} was rejected.",
//                    LogTimestamp = DateTime.Now
//                });

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = 0,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = 0,
//                    Status = "REJECTED"
//                };
//            }

//            if (dto.IsApproved)
//            {
//                application.StatusId = 2; // APPROVED
//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                var loan = new Loan
//                {
//                    LoanAppId = application.LoanAppId,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = application.AppliedAmount,
//                    DisbursedDate = DateTime.Now,
//                    StatusId = 2 // APPROVED
//                };

//                var savedLoan = await _loanRepository.AddLoanAsync(loan);

//                await _auditLogService.LogActionAsync(new AuditLogRequestDto
//                {
//                    UserId = application.Customer?.UserId ?? 0,
//                    Action = "Loan Approved",
//                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} approved and disbursed to AccountId {dto.AccountId}.",
//                    LogTimestamp = DateTime.Now
//                });

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = savedLoan.LoanId,
//                    AccountId = savedLoan.AccountId,
//                    DisbursedAmount = savedLoan.DisbursedAmount,
//                    Status = savedLoan.Status?.StatusName ?? "APPROVED"
//                };
//            }
//            else
//            {
//                application.StatusId = 3; // REJECTED
//                await _loanRepository.UpdateLoanApplicationAsync(application);

//                await _auditLogService.LogActionAsync(new AuditLogRequestDto
//                {
//                    UserId = application.Customer?.UserId ?? 0,
//                    Action = "Loan Rejected",
//                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} was rejected.",
//                    LogTimestamp = DateTime.Now
//                });

//                return new LoanDisbursementResponseDto
//                {
//                    LoanId = 0,
//                    AccountId = dto.AccountId,
//                    DisbursedAmount = 0,
//                    Status = "REJECTED"
//                };
//            }
//        }

//        // 3️⃣ Get All Loan Applications
//        public async Task<IEnumerable<LoanApplicationResponseDto>> GetAllLoanApplicationsAsync()
//        {
//            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
//            return apps.Select(app => new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                CustomerName = app.Customer?.FullName,
//                LoanTypeId = app.LoanTypeId,
//                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN",
//                AppliedDate = app.AppliedDate
//            });
//        }

//        // 4️⃣ Get Loan Application by ID
//        public async Task<LoanApplicationResponseDto> GetLoanApplicationByIdAsync(int loanAppId)
//        {
//            var app = await _loanRepository.GetLoanApplicationByIdAsync(loanAppId);
//            if (app == null)
//                throw new NotFoundException("Loan application not found.");

//            return new LoanApplicationResponseDto
//            {
//                LoanAppId = app.LoanAppId,
//                CustomerId = app.CustomerId,
//                CustomerName = app.Customer?.FullName,
//                LoanTypeId = app.LoanTypeId,
//                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
//                AppliedAmount = app.AppliedAmount,
//                TenureMonths = app.TenureMonths,
//                Purpose = app.Purpose,
//                Status = app.Status?.StatusName ?? "UNKNOWN",
//                AppliedDate = app.AppliedDate
//            };
//        }

//        // 5️⃣ Get All Disbursed Loans
//        public async Task<IEnumerable<LoanDisbursementResponseDto>> GetAllDisbursedLoansAsync()
//        {
//            var loans = await _loanRepository.GetAllLoansAsync();
//            return loans.Select(l => new LoanDisbursementResponseDto
//            {
//                LoanId = l.LoanId,
//                AccountId = l.AccountId,
//                DisbursedAmount = l.DisbursedAmount,
//                Status = l.Status?.StatusName ?? "UNKNOWN"
//            });
//        }

//        // 📌 Helper: Calculate Credit Score
//        private async Task<int> CalculateCreditScoreAsync(int accountId)
//        {
//            var transactions = await _transactionRepository.GetTransactionsByAccountIdAsync(accountId);
//            if (!transactions.Any()) return 500;

//            var deposits = transactions
//                .Where(t => t.TransactionType?.TransactionTypeName == "Deposit")
//                .Sum(t => t.Amount);

//            var withdrawals = transactions
//                .Where(t => t.TransactionType?.TransactionTypeName == "Withdrawal")
//                .Sum(t => t.Amount);

//            return deposits > withdrawals ? 700 : 550;
//        }

//        // 📌 Helper: Calculate Balance Trend
//        private async Task<decimal> CalculateBalanceTrendAsync(int accountId)
//        {
//            var transactions = (await _transactionRepository.GetTransactionsByAccountIdAsync(accountId))
//                .OrderBy(t => t.TransactionDate)
//                .ToList();

//            if (transactions.Count < 2) return 0;

//            var firstBalance = transactions.First().BalanceAfterTransaction;
//            var lastBalance = transactions.Last().BalanceAfterTransaction;

//            return lastBalance - firstBalance;
//        }
//        public bool ApproveLoan(int loanId, int employeeId)
//        {
//            var loan = _loanRepository.GetById(loanId);
//            if (loan == null) throw new LoanNotFoundException("Loan not found");

//            if (loan.Status != "Pending")
//                throw new InvalidOperationException("Loan already processed");

//            loan.Status = "Approved";
//            loan.ApprovedBy = employeeId;
//            loan.ApprovedDate = DateTime.Now;

//            _loanRepository.Update(loan);

//            // Optionally disburse funds
//            _transactionRepository.CreateTransaction(loan.CustomerId, loan.Amount, "Loan Disbursement");

//            _auditLogService.LogAsync(new AuditLogDto
//            {
//                UserId = employeeId,
//                Action = $"Loan Approved - LoanID: {loanId}"
//            });

//            return true;
//        }

//    }
//}

//-------------------------------------------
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
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ICustomerProfileRepository _customerRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAuditLogService _auditLogService;

        public LoanService(
            ILoanRepository loanRepository,
            ICustomerProfileRepository customerRepository,
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            IAuditLogService auditLogService)
        {
            _loanRepository = loanRepository;
            _customerRepository = customerRepository;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _auditLogService = auditLogService;
        }

        // 1️⃣ Customer applies for a loan
        public async Task<LoanApplicationResponseDto> ApplyForLoanAsync(LoanRequestDto request)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(request.CustomerId);
            if (customer == null)
                throw new NotFoundException("Customer not found.");

            var loanApp = new LoanApplication
            {
                CustomerId = request.CustomerId,
                LoanTypeId = request.LoanTypeId,
                AppliedAmount = request.AppliedAmount,
                TenureMonths = request.TenureMonths,
                Purpose = request.Purpose,
                StatusId = 1, // Pending
                AppliedDate = DateTime.Now
            };

            var savedApp = await _loanRepository.AddLoanApplicationAsync(loanApp);

            return new LoanApplicationResponseDto
            {
                LoanAppId = savedApp.LoanAppId,
                CustomerId = customer.CustomerId,
                CustomerName = customer.FullName,
                LoanTypeId = savedApp.LoanTypeId,
                LoanTypeName = savedApp.LoanType?.LoanTypeName ?? "N/A",
                AppliedAmount = savedApp.AppliedAmount,
                TenureMonths = savedApp.TenureMonths,
                Purpose = savedApp.Purpose,
                Status = "PENDING",
                AppliedDate = savedApp.AppliedDate
            };
        }

        // 2️⃣ Manager/Admin approves or rejects a loan
        public async Task<LoanDisbursementResponseDto> ApproveLoanAsync(LoanApprovalDto dto)
        {
            var application = await _loanRepository.GetLoanApplicationByIdAsync(dto.LoanAppId);
            if (application == null)
                throw new NotFoundException("Loan application not found.");

            var account = await _accountRepository.GetAccountByIdAsync(dto.AccountId);
            if (account == null)
                throw new NotFoundException("Account not found for disbursement.");

           
            
            // Credit score & balance trend eligibility check
            
            /*
            var creditScore = await CalculateCreditScoreAsync(account.AccountId);
            var balanceTrend = await CalculateBalanceTrendAsync(account.AccountId);

            if (creditScore < 600 || balanceTrend < 0)
            {
                application.StatusId = 3; // Rejected
                await _loanRepository.UpdateLoanApplicationAsync(application);

                await _auditLogService.LogActionAsync(new AuditLogRequestDto
                {
                    UserId = application.Customer?.UserId ?? 0,
                    Action = "Loan Rejected",
                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} was rejected (Low credit score).",
                    LogTimestamp = DateTime.Now
                });

                return new LoanDisbursementResponseDto
                {
                    LoanId = 0,
                    AccountId = dto.AccountId,
                    DisbursedAmount = 0,
                    Status = "REJECTED"
                };
            }
            */

   
            if (dto.IsApproved)
            {
                application.StatusId = 2; // Approved
                await _loanRepository.UpdateLoanApplicationAsync(application);

                var loan = new Loan
                {
                    LoanAppId = application.LoanAppId,
                    AccountId = dto.AccountId,
                    DisbursedAmount = application.AppliedAmount,
                    DisbursedDate = DateTime.Now,
                    StatusId = 2
                };

                var savedLoan = await _loanRepository.AddLoanAsync(loan);

                await _auditLogService.LogActionAsync(new AuditLogRequestDto
                {
                    UserId = application.Customer?.UserId ?? 0,
                    Action = "Loan Approved",
                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} approved and disbursed to AccountId {dto.AccountId}.",
                    LogTimestamp = DateTime.Now
                });

                return new LoanDisbursementResponseDto
                {
                    LoanId = savedLoan.LoanId,
                    AccountId = savedLoan.AccountId,
                    DisbursedAmount = savedLoan.DisbursedAmount,
                    Status = savedLoan.Status?.StatusName ?? "APPROVED"
                };
            }
            else
            {
                application.StatusId = 3; // Rejected
                await _loanRepository.UpdateLoanApplicationAsync(application);

                await _auditLogService.LogActionAsync(new AuditLogRequestDto
                {
                    UserId = application.Customer?.UserId ?? 0,
                    Action = "Loan Rejected",
                    Details = $"LoanAppId {application.LoanAppId} for {application.AppliedAmount} was rejected.",
                    LogTimestamp = DateTime.Now
                });

                return new LoanDisbursementResponseDto
                {
                    LoanId = 0,
                    AccountId = dto.AccountId,
                    DisbursedAmount = 0,
                    Status = "REJECTED"
                };
            }
        }

        // 3️⃣ Employee approves a loan (direct method)
        public async Task<bool> ApproveLoanByEmployeeAsync(int loanId, int employeeUserId)
        {
            var loan = await _loanRepository.GetLoanByIdAsync(loanId);
            if (loan == null)
                throw new NotFoundException("Loan not found.");

            if (loan.StatusId != 1) // Pending
                throw new InvalidOperationException("Loan is already processed.");

            loan.StatusId = 2; // Approved
            loan.DisbursedDate = DateTime.Now;

            await _loanRepository.UpdateLoanAsync(loan);

            await _transactionRepository.AddTransactionAsync(new Transactions
            {
                FromAccountId = loan.AccountId,
                ToAccount = loan.Account,
                Amount = loan.DisbursedAmount,
                TransactionDate = DateTime.Now,
                TransactionTypeId = 1, // Deposit
                BalanceAfterTransaction = (loan.Account?.Balance ?? 0m) + loan.DisbursedAmount
            });

            await _auditLogService.LogActionAsync(new AuditLogRequestDto
            {
                UserId = employeeUserId,
                Action = "Loan Approved by Employee",
                Details = $"LoanId {loan.LoanId} for {loan.DisbursedAmount} approved by EmployeeUserId {employeeUserId}.",
                LogTimestamp = DateTime.Now
            });

            return true;
        }

        // 4️⃣ Get all applications
        public async Task<IEnumerable<LoanApplicationResponseDto>> GetAllLoanApplicationsAsync()
        {
            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
            return apps.Select(app => new LoanApplicationResponseDto
            {
                LoanAppId = app.LoanAppId,
                CustomerId = app.CustomerId,
                CustomerName = app.Customer?.FullName,
                LoanTypeId = app.LoanTypeId,
                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
                AppliedAmount = app.AppliedAmount,
                TenureMonths = app.TenureMonths,
                Purpose = app.Purpose,
                Status = app.Status?.StatusName ?? "UNKNOWN",
                AppliedDate = app.AppliedDate
            });
        }

        // 5️⃣ Get application by ID
        public async Task<LoanApplicationResponseDto> GetLoanApplicationByIdAsync(int loanAppId)
        {
            var app = await _loanRepository.GetLoanApplicationByIdAsync(loanAppId);
            if (app == null)
                throw new NotFoundException("Loan application not found.");

            return new LoanApplicationResponseDto
            {
                LoanAppId = app.LoanAppId,
                CustomerId = app.CustomerId,
                CustomerName = app.Customer?.FullName,
                LoanTypeId = app.LoanTypeId,
                LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
                AppliedAmount = app.AppliedAmount,
                TenureMonths = app.TenureMonths,
                Purpose = app.Purpose,
                Status = app.Status?.StatusName ?? "UNKNOWN",
                AppliedDate = app.AppliedDate
            };
        }

        // 6️⃣ Get all disbursed loans
        public async Task<IEnumerable<LoanDisbursementResponseDto>> GetAllDisbursedLoansAsync()
        {
            var loans = await _loanRepository.GetAllLoansAsync();
            return loans.Select(l => new LoanDisbursementResponseDto
            {
                LoanId = l.LoanId,
                AccountId = l.AccountId,
                DisbursedAmount = l.DisbursedAmount,
                Status = l.Status?.StatusName ?? "UNKNOWN"
            });
        }

        // 
        /*
        private async Task<int> CalculateCreditScoreAsync(int accountId)
        {
            var transactions = await _transactionRepository.GetTransactionsByAccountIdAsync(accountId);
            if (!transactions.Any()) return 500;

            var deposits = transactions
                .Where(t => t.TransactionType?.TransactionTypeName == "Deposit")
                .Sum(t => t.Amount);

            var withdrawals = transactions
                .Where(t => t.TransactionType?.TransactionTypeName == "Withdrawal")
                .Sum(t => t.Amount);

            return deposits > withdrawals ? 700 : 550;
        }
        */

        //private async Task<decimal> CalculateBalanceTrendAsync(int accountId)
        //{
        //    var transactions = (await _transactionRepository.GetTransactionsByAccountIdAsync(accountId))
        //        .OrderBy(t => t.TransactionDate)
        //        .ToList();

        //    if (transactions.Count < 2) return 0;

        //    var firstBalance = transactions.First().BalanceAfterTransaction;
        //    var lastBalance = transactions.Last().BalanceAfterTransaction;

        //    return lastBalance - firstBalance;
        //}

        public async Task<IEnumerable<LoanApplicationResponseDto>> GetPendingLoanApplicationsAsync()
        {
            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
            return apps
                .Where(app => app.StatusId == 1)
                .Select(app => new LoanApplicationResponseDto
                {
                    LoanAppId = app.LoanAppId,
                    CustomerId = app.CustomerId,
                    CustomerName = app.Customer?.FullName,
                    LoanTypeId = app.LoanTypeId,
                    LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
                    AppliedAmount = app.AppliedAmount,
                    TenureMonths = app.TenureMonths,
                    Purpose = app.Purpose,
                    Status = "PENDING",
                    AppliedDate = app.AppliedDate
                });
        }

        public async Task<IEnumerable<LoanApplicationResponseDto>> GetApprovedLoanApplicationsAsync()
        {
            var apps = await _loanRepository.GetAllLoanApplicationsAsync();
            return apps
                .Where(app => app.StatusId == 2)
                .Select(app => new LoanApplicationResponseDto
                {
                    LoanAppId = app.LoanAppId,
                    CustomerId = app.CustomerId,
                    CustomerName = app.Customer?.FullName,
                    LoanTypeId = app.LoanTypeId,
                    LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
                    AppliedAmount = app.AppliedAmount,
                    TenureMonths = app.TenureMonths,
                    Purpose = app.Purpose,
                    Status = "APPROVED",
                    AppliedDate = app.AppliedDate
                });
        }
        public async Task<PagedResult<LoanApplicationResponseDto>> GetPendingLoanApplicationsPagedAsync(int pageNumber, int pageSize)
        {
            var apps = await _loanRepository.GetAllLoanApplicationsAsync();

            var pendingApps = apps.Where(app => app.StatusId == 1);

            var totalCount = pendingApps.Count();

            var pagedItems = pendingApps
                .OrderBy(app => app.AppliedDate) // You can change the sort field if needed
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(app => new LoanApplicationResponseDto
                {
                    LoanAppId = app.LoanAppId,
                    CustomerId = app.CustomerId,
                    CustomerName = app.Customer?.FullName,
                    LoanTypeId = app.LoanTypeId,
                    LoanTypeName = app.LoanType?.LoanTypeName ?? "N/A",
                    AppliedAmount = app.AppliedAmount,
                    TenureMonths = app.TenureMonths,
                    Purpose = app.Purpose,
                    Status = "PENDING",
                    AppliedDate = app.AppliedDate
                })
                .ToList();

            return new PagedResult<LoanApplicationResponseDto>
            {
                Items = pagedItems,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

    }
}
