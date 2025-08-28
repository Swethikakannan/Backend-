//using MaverickBank.Interfaces;
//using MaverickBank.Model.DTOs;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;

//namespace MaverickBank.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize(Roles = "Admin,Manager")] // Adjust roles as per your system
//    public class EmployeeController : ControllerBase
//    {
//        private readonly IEmployeeService _employeeService;

//        // ✅ Only one constructor — inject service only
//        public EmployeeController(IEmployeeService employeeService)
//        {
//            _employeeService = employeeService;
//        }

//        // POST: api/Employee
//        [HttpPost]
//        public async Task<IActionResult> AddEmployee([FromBody] EmployeeRequestDto dto)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var employee = await _employeeService.AddEmployeeAsync(dto);
//            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, employee);
//        }

//        // GET: api/Employee
//        [HttpGet]
//        public async Task<IActionResult> GetAllEmployees()
//        {
//            var employees = await _employeeService.GetAllEmployeesAsync();
//            return Ok(employees);
//        }

//        // GET: api/Employee/{id}
//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetEmployeeById(int id)
//        {
//            var employee = await _employeeService.GetEmployeeByIdAsync(id);
//            if (employee == null)
//                return NotFound();

//            return Ok(employee);
//        }

//        // PUT: api/Employee/{id}
//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeRequestDto dto)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            var updated = await _employeeService.UpdateEmployeeAsync(id, dto);
//            if (updated == null)
//                return NotFound();

//            return Ok(updated);
//        }

//        // DELETE: api/Employee/{id}
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteEmployee(int id)
//        {
//            var deleted = await _employeeService.DeleteEmployeeAsync(id);
//            if (!deleted)
//                return NotFound();

//            return NoContent();
//        }
//    }
//}

using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MaverickBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Adjust roles as per your system
    [EnableCors("DefaultCORS")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILoanService _loanService;

        // ✅ Inject both EmployeeService and LoanService
        public EmployeeController(IEmployeeService employeeService, ILoanService loanService)
        {
            _employeeService = employeeService;
            _loanService = loanService;
        }

        // POST: api/Employee
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _employeeService.AddEmployeeAsync(dto);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, employee);
        }

        // GET: api/Employee
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            return Ok(employees);
        }

        // GET: api/Employee/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // PUT: api/Employee/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _employeeService.UpdateEmployeeAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/Employee/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);
            if (!deleted)
                return NotFound(new { message = "Employee not found" });

            return Ok(new { message = "Employee deleted successfully" });
        }

        // ==============================
        // 📌 Loan Management for Employee
        // ==============================

        // GET: api/Employee/{employeeId}/pending-loans
        [HttpGet("{employeeId}/pending-loans")]
        public async Task<IActionResult> GetPendingLoans(int employeeId)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
            if (employee == null)
                return NotFound($"Employee with ID {employeeId} not found.");

            var pendingLoans = await _loanService.GetPendingLoanApplicationsAsync();
            return Ok(pendingLoans);
        }

        // PUT: api/Employee/{employeeId}/approve-loan
        [HttpPut("{employeeId}/approve-loan")]
        public async Task<IActionResult> ApproveLoan(int employeeId, [FromBody] LoanApprovalDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
            if (employee == null)
                return NotFound($"Employee with ID {employeeId} not found.");

            var result = await _loanService.ApproveLoanAsync(dto);
            return Ok(result);
        }
        // GET: api/Employee/{employeeId}/approved-loans
        [HttpGet("{employeeId}/approved-loans")]
        public async Task<IActionResult> GetApprovedLoans(int employeeId)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
            if (employee == null)
                return NotFound($"Employee with ID {employeeId} not found.");

            var approvedLoans = await _loanService.GetApprovedLoanApplicationsAsync();
            return Ok(approvedLoans);
        }
        [HttpGet("paged")]
        public async Task<IActionResult> GetEmployeesPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var pagedEmployees = PaginationHelper.GetPagedResult(employees, pageNumber, pageSize);
            return Ok(pagedEmployees);
        }


    }
}
