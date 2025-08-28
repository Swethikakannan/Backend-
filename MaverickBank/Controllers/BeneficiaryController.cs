using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MaverickBank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Customer")]
    public class BeneficiaryController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiaryService;

        public BeneficiaryController(IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        // 1️⃣ Add Beneficiary
        [HttpPost]
        public async Task<IActionResult> AddBeneficiary([FromBody] BeneficiaryRequestDto dto)
        {
            var result = await _beneficiaryService.AddBeneficiaryAsync(dto);
            return CreatedAtAction(nameof(GetByCustomerId), new { customerId = result.CustomerId }, result);
        }

        // 2️⃣ Get All Beneficiaries by CustomerId
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomerId(int customerId)
        {
            var result = await _beneficiaryService.GetBeneficiariesByCustomerIdAsync(customerId);
            return Ok(result);
        }

        // 3️⃣ Delete a Beneficiary
        [HttpDelete("{beneficiaryId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int beneficiaryId)
        {
            var success = await _beneficiaryService.DeleteBeneficiaryAsync(beneficiaryId);
            if (!success)
                return NotFound(new { Message = "Beneficiary not found." });

            return NoContent();
        }
    }
}
