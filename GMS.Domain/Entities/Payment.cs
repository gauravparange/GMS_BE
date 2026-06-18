using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int? SubscriptionId { get; set; }
        public decimal? Amount { get; set; }
        public decimal? PaymentMode { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? Notes { get; set; }
    }
}
