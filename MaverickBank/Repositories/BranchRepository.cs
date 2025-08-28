using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaverickBank.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly ApplicationDbContext _context;

        public BranchRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BranchMaster>> GetAllBranchesAsync()
        {
            return await _context.BranchMasters.ToListAsync();
        }

        public async Task<BranchMaster> GetBranchByIdAsync(int branchId)
        {
            return await _context.BranchMasters
                                 .FirstOrDefaultAsync(b => b.BranchId == branchId);
        }

        public async Task<BranchMaster> GetBranchByIfscAsync(string ifscCode)
        {
            return await _context.BranchMasters
                                 .FirstOrDefaultAsync(b => b.IfscCode == ifscCode);
        }
    }
}
