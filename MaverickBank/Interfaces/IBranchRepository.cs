using System.Collections.Generic;
using System.Threading.Tasks;
using MaverickBank.Model.Entities;

namespace MaverickBank.Interfaces
{
    public interface IBranchRepository
    {
        Task<IEnumerable<BranchMaster>> GetAllBranchesAsync();
        Task<BranchMaster> GetBranchByIdAsync(int branchId);
        Task<BranchMaster> GetBranchByIfscAsync(string ifscCode);
    }
}