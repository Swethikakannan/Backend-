using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface ILoanRepository
    {
        Task<LoanApplication> AddLoanApplicationAsync(LoanApplication application);
        Task<IEnumerable<LoanApplication>> GetAllLoanApplicationsAsync();
        Task<LoanApplication> GetLoanApplicationByIdAsync(int loanAppId);
        Task UpdateLoanApplicationAsync(LoanApplication application);

        Task<Loan> AddLoanAsync(Loan loan);
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan> GetLoanByIdAsync(int loanId);
        Task UpdateLoanAsync(Loan loan);
    }
}

