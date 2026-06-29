using GMS.Domain;
using GMS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GMS.Persistence.Repositories
{
    public class SubscriptionRepository : GenericRepository<MemberSubscription>, ISubscriptionRepository
    {
        public SubscriptionRepository(GymDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MemberSubscription>> GetByMemberIdAsync(int memberId)
        {
            return await _dbSet
                .Where(ms => ms.MemberId == memberId)
                .ToListAsync();
        }

        public async Task<IEnumerable<MemberSubscription>> GetActiveSubscriptionsAsync()
        {
            return await _dbSet
                .Where(ms => ms.Status == "Active")
                .ToListAsync();
        }
    }
}