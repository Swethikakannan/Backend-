using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Repositories
{
    public class CustomerProfileRepository : ICustomerProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get customer by ID (async) with related data
        public async Task<CustomerProfile> GetCustomerByIdAsync(int customerId)
        {
            return await _context.CustomerProfiles
                .Include(c => c.Accounts)
                .Include(c => c.LoanApplications)
                .Include(c => c.Beneficiaries)
                .Include(c => c.User)
                .Include(c => c.Gender)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        // Get customer by ID (sync) with related data
        public CustomerProfile GetCustomerById(int id)
        {
            return _context.CustomerProfiles
                .Include(c => c.Accounts)
                .Include(c => c.LoanApplications)
                .Include(c => c.Beneficiaries)
                .Include(c => c.User)
                .Include(c => c.Gender)
                .AsNoTracking()
                .FirstOrDefault(c => c.CustomerId == id);
        }

        // Get customer by UserId
        public CustomerProfile GetCustomerByUserId(int userId)
        {
            return _context.CustomerProfiles
                .Include(c => c.User)
                .AsNoTracking()
                .FirstOrDefault(c => c.UserId == userId);
        }

        // Add a new customer
        public bool AddCustomer(CustomerProfile customer)
        {
            var existingCustomer = GetCustomerByUserId(customer.UserId);
            if (existingCustomer != null)
                return false;

            _context.CustomerProfiles.Add(customer);
            return true;
        }

        // Get all customers (async) with related data
        public async Task<IEnumerable<CustomerProfile>> GetAllCustomersAsync()
        {
            return await _context.CustomerProfiles
                .Include(c => c.Accounts)
                .Include(c => c.LoanApplications)
                .Include(c => c.Beneficiaries)
                .Include(c => c.User)
                .Include(c => c.Gender)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get all customers (sync) with related data
        public IEnumerable<CustomerProfile> GetAllCustomers()
        {
            return _context.CustomerProfiles
                .Include(c => c.Accounts)
                .Include(c => c.LoanApplications)
                .Include(c => c.Beneficiaries)
                .Include(c => c.User)
                .Include(c => c.Gender)
                .AsNoTracking()
                .ToList();
        }

        // Get paged customers
        public async Task<PagedResult<CustomerProfile>> GetCustomersPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.CustomerProfiles
                .Include(c => c.Accounts)
                .Include(c => c.LoanApplications)
                .Include(c => c.Beneficiaries)
                .Include(c => c.User)
                .Include(c => c.Gender)
                .OrderBy(c => c.FullName)
                .AsNoTracking();

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<CustomerProfile>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // Save changes to database
        public bool Save()
        {
            return _context.SaveChanges() > 0;
        }
    }
}
