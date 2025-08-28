using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;

namespace MaverickBank.Interfaces
{
    public interface ICustomerProfileService
    {
        string AddCustomer(CustomerProfileDto dto);
        CustomerProfile GetCustomer(int id);
        IEnumerable<CustomerProfile> GetAll();
        bool AddCustomer(CustomerProfile customer);
        bool UpdateCustomerProfile(int customerId, UpdateCustomerProfileDto dto);
        Task<PagedResult<CustomerProfileDto>> GetCustomersPagedAsync(int pageNumber, int pageSize);
        //bool DeleteProfile(int id);
        Task<List<CustomerDto>> GetAllCustomersWithDetailsAsync();
    }
}

