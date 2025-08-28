using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MaverickBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        // Apply for Loan
        [HttpPost("apply")]
        public async Task<ActionResult<LoanApplicationResponseDto>> ApplyForLoan([FromBody] LoanRequestDto request)
        {
            var response = await _loanService.ApplyForLoanAsync(request);
            return Ok(response);
        }

        // Approve/Reject Loan
        [HttpPut("approve")]
        public async Task<ActionResult<LoanDisbursementResponseDto>> ApproveLoan([FromBody] LoanApprovalDto dto)
        {
            var response = await _loanService.ApproveLoanAsync(dto);
            return Ok(response);
        }

        // Get all Loan Applications
        [HttpGet("applications")]
        public async Task<ActionResult<IEnumerable<LoanApplicationResponseDto>>> GetAllApplications()
        {
            var result = await _loanService.GetAllLoanApplicationsAsync();
            return Ok(result);
        }

        // Get Loan Application by ID
        [HttpGet("application/{id}")]
        public async Task<ActionResult<LoanApplicationResponseDto>> GetLoanApplicationById(int id)
        {
            var result = await _loanService.GetLoanApplicationByIdAsync(id);
            return Ok(result);
        }

        // Get all Disbursed Loans
        [HttpGet("disbursed")]
        public async Task<ActionResult<IEnumerable<LoanDisbursementResponseDto>>> GetDisbursedLoans()
        {
            var result = await _loanService.GetAllDisbursedLoansAsync();
            return Ok(result);
        }
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingLoanApplications()
        {
            var result = await _loanService.GetPendingLoanApplicationsAsync();
            return Ok(result);
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetLoansPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var loans = await _loanService.GetAllLoanApplicationsAsync();
            var pagedLoans = loans
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(pagedLoans);
        }
    }
}
