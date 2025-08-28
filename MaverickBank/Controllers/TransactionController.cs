using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MaverickBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("DefaultCORS")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> DepositAsync([FromBody] DepositDto dto)
        {
            var result = await _transactionService.DepositAsync(dto);
            return Ok(result);
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> WithdrawAsync([FromBody] TransactionDto dto)
        {
            var result = await _transactionService.WithdrawAsync(dto);
            return Ok(result);
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> TransferAsync([FromBody] TransferDto dto)
        {
            var result = await _transactionService.TransferAsync(dto);
            return Ok(result);
        }

        [HttpGet("account/{accountId}")]
        public async Task<IActionResult> GetByAccountIdAsync(int accountId)
        {
            var result = await _transactionService.GetTransactionsByAccountId(accountId);
            return Ok(result);
        }

        [HttpGet("{transactionId}")]
        public async Task<IActionResult> GetByIdAsync(int transactionId)
        {
            var result = await _transactionService.GetTransactionById(transactionId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _transactionService.GetAllTransactions();
            return Ok(result);
        }
        [HttpGet("paged")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetTransactionsPaged(int pageNumber = 1, int pageSize = 10)
        {
            var pagedTransactions = await _transactionService.GetTransactionsPagedAsync(pageNumber, pageSize);
            return Ok(pagedTransactions);
        }

    }
}
