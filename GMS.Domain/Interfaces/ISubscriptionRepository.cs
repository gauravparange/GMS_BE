using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMS.Domain.Interfaces
{
    public interface ISubscriptionRepository : IGenericRepository<MemberSubscription>
    {
        Task<IEnumerable<MemberSubscription>> GetByMemberIdAsync(int memberId);
        Task<IEnumerable<MemberSubscription>> GetActiveSubscriptionsAsync();
    }
}
