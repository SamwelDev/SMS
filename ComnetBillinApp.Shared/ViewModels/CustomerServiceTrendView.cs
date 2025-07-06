using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
   public class CustomerServiceTrendView
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public List<ServiceTrend> ServiceTrends { get; set; } = new();
    }
}
