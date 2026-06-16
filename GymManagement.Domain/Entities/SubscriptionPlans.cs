using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement
{
    public class SubscriptionPlans
    {
        public int PlanId { get; set; }
        public string? PlanName { get; set; }
        public int? DurationDays { get; set; }
        public decimal Amount { get; set; }
        public Boolean IsActive { get; set; }
    }
}
