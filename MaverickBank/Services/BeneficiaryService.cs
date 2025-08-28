using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MaverickBank.Exceptions;
using MaverickBank.Interfaces;
using MaverickBank.Model.DTOs;
using MaverickBank.Model.Entities;

namespace MaverickBank.Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IBeneficiaryRepository _beneficiaryRepository;
        private readonly ICustomerProfileRepository _customerRepository;
        private readonly IBranchRepository _branchRepository;

        public BeneficiaryService(
            IBeneficiaryRepository beneficiaryRepository,
            ICustomerProfileRepository customerRepository,
            IBranchRepository branchRepository)
        {
            _beneficiaryRepository = beneficiaryRepository;
            _customerRepository = customerRepository;
            _branchRepository = branchRepository;
        }

        public async Task<BeneficiaryResponseDto> AddBeneficiaryAsync(BeneficiaryRequestDto dto)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new NotFoundException("Customer not found.");

            var branch = await _branchRepository.GetBranchByIdAsync(dto.BranchId);
            if (branch == null)
                throw new NotFoundException("Branch not found.");

            var beneficiary = new Beneficiary
            {
                CustomerId = dto.CustomerId,
                BeneficiaryName = dto.BeneficiaryName,
                BeneficiaryAccountNumber = dto.BeneficiaryAccountNumber,
                BankName = dto.BankName,
                BranchId = dto.BranchId,
                IfscCode = dto.IfscCode
            };

            var saved = await _beneficiaryRepository.AddBeneficiaryAsync(beneficiary);

            return new BeneficiaryResponseDto
            {
                BeneficiaryId = saved.BeneficiaryId,
                CustomerId = saved.CustomerId,
                BeneficiaryName = saved.BeneficiaryName,
                BeneficiaryAccountNumber = saved.BeneficiaryAccountNumber,
                BankName = saved.BankName,
                BranchName = saved.Branch?.BranchName ?? "N/A",
                IfscCode = saved.IfscCode,
                AddedDate = saved.AddedDate
            };
        }

        public async Task<IEnumerable<BeneficiaryResponseDto>> GetBeneficiariesByCustomerIdAsync(int customerId)
        {
            var list = await _beneficiaryRepository.GetBeneficiariesByCustomerIdAsync(customerId);

            return list.Select(b => new BeneficiaryResponseDto
            {
                BeneficiaryId = b.BeneficiaryId,
                CustomerId = b.CustomerId,
                BeneficiaryName = b.BeneficiaryName,
                BeneficiaryAccountNumber = b.BeneficiaryAccountNumber,
                BankName = b.BankName,
                BranchName = b.Branch?.BranchName ?? "N/A",
                IfscCode = b.IfscCode,
                AddedDate = b.AddedDate
            });
        }

        public async Task<bool> DeleteBeneficiaryAsync(int beneficiaryId)
        {
            return await _beneficiaryRepository.DeleteBeneficiaryAsync(beneficiaryId);
        }
    }
}
