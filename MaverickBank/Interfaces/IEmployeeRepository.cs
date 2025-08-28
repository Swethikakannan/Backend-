using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee> AddAsync(Employee employee);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Employee employee);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<Employee>> GetEmployeesPagedAsync(int pageNumber, int pageSize);
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();//pagination
    }
}