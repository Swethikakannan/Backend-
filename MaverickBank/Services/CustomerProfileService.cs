
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Services
{
    public class CustomerProfileService : ICustomerProfileService
    {
        private readonly ICustomerProfileRepository _repository;

        public CustomerProfileService(ICustomerProfileRepository repository)
        {
            _repository = repository;
        }

        // Add customer using DTO
        public string AddCustomer(CustomerProfileDto dto)
        {
            var existingCustomer = _repository.GetCustomerByUserId(dto.UserId);
            if (existingCustomer != null)
                return "Customer already exists.";

            var customer = new CustomerProfile
            {
                UserId = dto.UserId,
                FullName = dto.FullName,
                GenderId = dto.GenderId,
                Dob = dto.Dob,
                PhoneNumber = dto.PhoneNumber,
                AadharNumber = dto.AadharNumber,
                PanNumber = dto.PanNumber,
                Address = dto.Address,
                City = dto.City,
                State = dto.State
            };

            _repository.AddCustomer(customer);
            _repository.Save();

            return "Customer created successfully!";
        }

        // Get customer by ID (sync)
        public CustomerProfile GetCustomer(int id)
        {
            return _repository.GetCustomerById(id);
        }

        // Get all customers (sync)
        public IEnumerable<CustomerProfile> GetAll()
        {
            return _repository.GetAllCustomers();
        }

        // Add customer using entity
        public bool AddCustomer(CustomerProfile customer)
        {
            _repository.AddCustomer(customer);
            return _repository.Save();
        }

        // Update customer profile
        public bool UpdateCustomerProfile(int customerId, UpdateCustomerProfileDto updatedData)
        {
            var customer = _repository.GetCustomerById(customerId);
            if (customer == null) return false;

            customer.PhoneNumber = updatedData.PhoneNumber;
            customer.City = updatedData.City;
            customer.State = updatedData.State;

            return _repository.Save();
        }

        // Get customers paged
        public async Task<PagedResult<CustomerProfileDto>> GetCustomersPagedAsync(int pageNumber, int pageSize)
        {
            var pagedResult = await _repository.GetCustomersPagedAsync(pageNumber, pageSize);

            var dtoItems = pagedResult.Items.Select(c => new CustomerProfileDto
            {
                UserId = c.UserId,
                FullName = c.FullName,
                GenderId = c.GenderId,
                Dob = c.Dob,
                PhoneNumber = c.PhoneNumber,
                AadharNumber = c.AadharNumber,
                PanNumber = c.PanNumber,
                Address = c.Address,
                City = c.City,
                State = c.State
            });

            return new PagedResult<CustomerProfileDto>
            {
                Items = dtoItems,
                TotalItems = pagedResult.TotalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // ✅ NEW: Get all customers with accounts (DTO)
        public async Task<List<CustomerDto>> GetAllCustomersWithDetailsAsync()
        {
            var customers = await _repository.GetAllCustomersAsync();

            var customerDtos = customers.Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                Accounts = c.Accounts?.Select(a => new AccountDto
                {
                    AccountId = a.AccountId,
                    Balance = a.Balance,
                    AccountTypeId = a.AccountTypeId,
                    BranchId = a.BranchId,
                    AccountNumber = a.AccountNumber,
                    StatusId = a.StatusId
                }).ToList() ?? new List<AccountDto>()
            }).ToList();

            return customerDtos;
        }
    }
}
