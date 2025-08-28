using MaverickBank.Contexts;
using MaverickBank.Interfaces;
using MaverickBank.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MaverickBank.Repositories
{
    public class BeneficiaryRepository : IBeneficiaryRepository
    {
        private readonly ApplicationDbContext _context;

        public BeneficiaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Beneficiary> AddBeneficiaryAsync(Beneficiary beneficiary)
        {
            _context.Beneficiaries.Add(beneficiary);
            await _context.SaveChangesAsync();
            return beneficiary;
        }

        public async Task<IEnumerable<Beneficiary>> GetBeneficiariesByCustomerIdAsync(int customerId)
        {
            return await _context.Beneficiaries
                .Include(b => b.Branch)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<Beneficiary> GetBeneficiaryByIdAsync(int beneficiaryId)
        {
            return await _context.Beneficiaries
                .Include(b => b.Branch)
                .FirstOrDefaultAsync(b => b.BeneficiaryId == beneficiaryId);
        }

        public async Task<bool> DeleteBeneficiaryAsync(int beneficiaryId)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(beneficiaryId);
            if (beneficiary == null) return false;

            _context.Beneficiaries.Remove(beneficiary);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
