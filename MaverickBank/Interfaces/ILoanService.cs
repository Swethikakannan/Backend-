using MaverickBank.Model.DTOs;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Security.AccessControl;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface ILoanService
    {
        Task<LoanApplicationResponseDto> ApplyForLoanAsync(LoanRequestDto request);
        Task<IEnumerable<LoanApplicationResponseDto>> GetAllLoanApplicationsAsync();
        Task<LoanApplicationResponseDto> GetLoanApplicationByIdAsync(int loanAppId);
        Task<LoanDisbursementResponseDto> ApproveLoanAsync(LoanApprovalDto approvalDto);
        Task<IEnumerable<LoanDisbursementResponseDto>> GetAllDisbursedLoansAsync();
        Task<IEnumerable<LoanApplicationResponseDto>> GetPendingLoanApplicationsAsync();
        Task<IEnumerable<LoanApplicationResponseDto>> GetApprovedLoanApplicationsAsync();


    }
}