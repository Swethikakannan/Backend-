using Castle.Core.Resource;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface ICustomerProfileRepository
    {
        bool AddCustomer(CustomerProfile customer);
        CustomerProfile GetCustomerById(int customerId);
        CustomerProfile GetCustomerByUserId(int userId);
        IEnumerable<CustomerProfile> GetAllCustomers();

        Task<IEnumerable<CustomerProfile>> GetAllCustomersAsync();
        Task<CustomerProfile> GetCustomerByIdAsync(int customerId);
        Task<PagedResult<CustomerProfile>> GetCustomersPagedAsync(int pageNumber, int pageSize);
        bool Save();
    }
}
