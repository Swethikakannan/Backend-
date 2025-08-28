using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface IBeneficiaryRepository
    {
        Task<Beneficiary> AddBeneficiaryAsync(Beneficiary beneficiary);
        Task<IEnumerable<Beneficiary>> GetBeneficiariesByCustomerIdAsync(int customerId);
        Task<Beneficiary> GetBeneficiaryByIdAsync(int beneficiaryId);
        Task<bool> DeleteBeneficiaryAsync(int beneficiaryId);
    }
}