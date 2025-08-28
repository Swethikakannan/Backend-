using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace MaverickBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableCors("DefaultCORS")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        //  POST: Create Account
        [HttpPost("Create")]
        public IActionResult CreateAccount([FromBody] AccountCreateDto dto)
        {
            var result = _accountService.CreateAccount(dto);
            if (result == null)
                return BadRequest("Customer not found.");
            return Ok(result);
        }

        //  GET: Get account by ID
        [HttpGet("{id}")]
        public IActionResult GetAccountById(int id)
        {
            var result = _accountService.GetAccountById(id);
            if (result == null)
                return NotFound("Account not found.");
            return Ok(result);
        }

        // GET: Get all accounts for a customer
        [HttpGet("customer/{customerId}")]
        public IActionResult GetAccountsByCustomerId(int customerId)
        {
            var result = _accountService.GetAccountsByCustomerId(customerId);
            return Ok(result);
        }

        // PUT: Close account
        [Authorize(Roles = "Employee,Admin")]
        [HttpPut("close/{id}")]
        public IActionResult CloseAccount(int id)
        {
            try
            {
                var result = _accountService.CloseAccount(id);
                if (!result) return NotFound("Account not found.");
                return Ok("Account closed successfully.");
            }
            catch (InvalidOperationException ex) // already closed
            {
                return BadRequest(ex.Message);
            }
            catch (ResourceNotFoundException ex) // account not found
            {
                return NotFound(ex.Message);
            }
        }
    }
}
