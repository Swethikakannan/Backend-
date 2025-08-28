

//using MaverickBank.Interfaces;
//using MaverickBank.Model.Entities;
//using MaverickBank.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;

//namespace MaverickBank.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CustomerProfileController : ControllerBase
//    {
//        private readonly ICustomerProfileRepository _customerRepository;

//        // Constructor with dependency injection
//        public CustomerProfileController(ICustomerProfileRepository customerRepository)
//        {
//            _customerRepository = customerRepository;
//        }
//        //private readonly ICustomerProfileService _customerService;

//        //public CustomerController(ICustomerProfileService customerService)
//        //{
//        //    _customerService = customerService;
//        //}

//        //  GET: api/CustomerProfile/all
//        [HttpGet("all")]
//        [Authorize(Roles = "Admin")]
//        public IActionResult GetAllCustomers()
//        {
//            var customers = _customerRepository.GetAllCustomers();
//            return Ok(customers);
//        }

//        //  GET: api/CustomerProfile/{id}
//        [HttpGet("{id}")]
//        [Authorize(Roles = "Admin,Customer")]
//        public IActionResult GetCustomerById(int id)
//        {
//            var customer = _customerRepository.GetCustomerById(id);
//            if (customer == null)
//                return NotFound("Customer not found.");
//            return Ok(customer);
//        }

//        //  POST: api/CustomerProfile/add
//        [HttpPost("add")]
//        [Authorize(Roles = "Admin")]
//        public IActionResult AddCustomer([FromBody] CustomerProfile customer)
//        {
//            if (!ModelState.IsValid)
//                return BadRequest(ModelState);

//            _customerRepository.AddCustomer(customer);
//            bool success = _customerRepository.Save();

//            if (!success)
//                return StatusCode(500, "Could not save customer to the database.");

//            return Ok("Customer added successfully.");
//        }
//        //[HttpPut("update/{id}")]
//        //public IActionResult UpdateProfile(int id, [FromBody] UpdateCustomerProfileDto dto)
//        //{
//        //    var result = _customerService.UpdateCustomerProfileDto(id, dto);
//        //    if (!result) return NotFound("Customer not found.");

//        //    return Ok("Profile updated successfully.");
//        //}

//    }
//}

using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace MaverickBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableCors("DefaultCORS")]
    public class CustomerProfileController : ControllerBase
    {
        private readonly ICustomerProfileService _customerService;

        public CustomerProfileController(ICustomerProfileService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllCustomers()
        {
            var customers = _customerService.GetAll();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = _customerService.GetCustomer(id);
            if (customer == null)
                return NotFound("Customer not found.");
            return Ok(customer);
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCustomer([FromBody] CustomerProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _customerService.AddCustomer(dto);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "Customer,Admin")]
        public IActionResult UpdateProfile(int id, [FromBody] UpdateCustomerProfileDto dto)
        {
            var result = _customerService.UpdateCustomerProfile(id, dto);
            if (!result) return NotFound("Customer not found.");

            return Ok("Profile updated successfully.");
        }

        [HttpGet("paged")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetCustomersPaged(int pageNumber = 1, int pageSize = 10)
        {
            var pagedResult = await _customerService.GetCustomersPagedAsync(pageNumber, pageSize);

            return Ok(pagedResult);
        }

    }
}
