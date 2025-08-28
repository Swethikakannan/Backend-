using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaverickBank.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDbContext _context;

        public LoanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LoanApplication> AddLoanApplicationAsync(LoanApplication application)
        {
            _context.LoanApplications.Add(application);
            await _context.SaveChangesAsync();
            return application;
        }

        public async Task<LoanApplication> GetLoanApplicationByIdAsync(int id)
        {
            return await _context.LoanApplications
                .Include(l => l.LoanType)
                .Include(l => l.Customer)
                .Include(l => l.Status)
                .FirstOrDefaultAsync(l => l.LoanAppId == id);
        }

        public async Task<IEnumerable<LoanApplication>> GetAllLoanApplicationsAsync()
        {
            return await _context.LoanApplications
                .Include(l => l.LoanType)
                .Include(l => l.Customer)
                .Include(l => l.Status)
                .ToListAsync();
        }

        public async Task<Loan> AddLoanAsync(Loan loan)
        {
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await _context.Loans
                .Include(l => l.LoanApplication)
                .Include(l => l.Account)
                .Include(l => l.Status)
                .ToListAsync();
        }

        public async Task UpdateLoanApplicationAsync(LoanApplication application)
        {
            _context.LoanApplications.Update(application);
            await _context.SaveChangesAsync();
        }
        public async Task<Loan> GetLoanByIdAsync(int loanId)
        {
            return await _context.Loans
                .Include(l => l.Account)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);
        }
        public async Task UpdateLoanAsync(Loan loan)
        {
            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();
        }
    }
}
