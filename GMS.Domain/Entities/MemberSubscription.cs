using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMS.Domain
{
    public class MemberSubscription
    {
        public int MemberSubscriptionId { get; set; }
        public int? MemberId { get; set; }
        public int? PlanId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Amount { get; set; }
        public string? Status { get; set; }

    }
}
