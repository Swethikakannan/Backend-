using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;
using MaverickBank.Model.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBranchRepository _branchRepository;

        public EmployeeService(IEmployeeRepository employeeRepository, IBranchRepository branchRepository)
        {
            _employeeRepository = employeeRepository;
            _branchRepository = branchRepository;
        }

        public async Task<EmployeeResponseDto> AddEmployeeAsync(EmployeeRequestDto dto)
        {
            var branch = await _branchRepository.GetBranchByIdAsync(dto.BranchId);
            if (branch == null)
                throw new NotFoundException("Branch not found.");

            var employee = new Employee
            {
                UserId = dto.UserId,
                FullName = dto.FullName,
                BranchId = dto.BranchId,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                JoinedDate = DateTime.Now
            };

            var savedEmployee = await _employeeRepository.AddAsync(employee);

            return new EmployeeResponseDto
            {
                EmployeeId = savedEmployee.EmployeeId,
                FullName = savedEmployee.FullName,
                BranchName = branch.BranchName,
                Email = savedEmployee.Email,
                PhoneNumber = savedEmployee.PhoneNumber,
                JoinedDate = savedEmployee.JoinedDate
            };
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return employees.Select(e => new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                FullName = e.FullName,
                BranchName = e.Branch?.BranchName,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                JoinedDate = e.JoinedDate
            });
        }

        public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id)
        {
            var e = await _employeeRepository.GetByIdAsync(id);
            if (e == null)
                throw new NotFoundException("Employee not found.");

            return new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                FullName = e.FullName,
                BranchName = e.Branch?.BranchName,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                JoinedDate = e.JoinedDate
            };
        }

        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeRequestDto dto)
        {
            var existing = await _employeeRepository.GetByIdAsync(id);
            if (existing == null)
                throw new NotFoundException("Employee not found.");

            existing.FullName = dto.FullName;
            existing.BranchId = dto.BranchId;
            existing.Email = dto.Email;
            existing.PhoneNumber = dto.PhoneNumber;

            return await _employeeRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteAsync(id);
        }
        public async Task<PagedResult<EmployeeResponseDto>> GetEmployeesPagedAsync(int pageNumber, int pageSize)
        {
            var allEmployees = await _employeeRepository.GetAllEmployeesAsync();  // await here

            var totalCount = allEmployees.Count();

            var items = allEmployees
                .OrderBy(e => e.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var dtoItems = items.Select(e => new EmployeeResponseDto
            {
                EmployeeId = e.EmployeeId,
                FullName = e.FullName,
                BranchName = e.Branch?.BranchName ?? "N/A",
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                JoinedDate = e.JoinedDate
            });

            return new PagedResult<EmployeeResponseDto>
            {
                Items = dtoItems,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }





    }
}

