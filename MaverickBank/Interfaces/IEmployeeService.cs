using MaverickBank.Model.DTOs;
using MaverickBank.Model.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MaverickBank.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeResponseDto> AddEmployeeAsync(EmployeeRequestDto dto);
        Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id);
        Task<bool> UpdateEmployeeAsync(int id, EmployeeRequestDto dto);
        Task<bool> DeleteEmployeeAsync(int id);
        Task<PagedResult<EmployeeResponseDto>> GetEmployeesPagedAsync(int pageNumber, int pageSize);

    }
}
