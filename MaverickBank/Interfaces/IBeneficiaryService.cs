using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.DTOs;

namespace MaverickBank.Interfaces
{
    public interface IBeneficiaryService
    {
        Task<BeneficiaryResponseDto> AddBeneficiaryAsync(BeneficiaryRequestDto dto);
        Task<IEnumerable<BeneficiaryResponseDto>> GetBeneficiariesByCustomerIdAsync(int customerId);
        Task<bool> DeleteBeneficiaryAsync(int beneficiaryId);
    }
}
