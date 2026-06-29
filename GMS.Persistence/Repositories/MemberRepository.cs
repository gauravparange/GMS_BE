using GMS.Domain;
using GMS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GMS.Persistence.Repositories
{
    public class MemberRepository : GenericRepository<Members>, IMemberRepository
    {
        public MemberRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<Members?> GetByMemberCodeAsync(string memberCode)
        {
            return await _dbSet
                .FirstOrDefaultAsync(m => m.MemberCode == memberCode);
        }

        public async Task<bool> ExistsByMobileAsync(string mobile)
        {
            return await _dbSet
                .AnyAsync(m => m.Mobile == mobile);
        }
    }
}