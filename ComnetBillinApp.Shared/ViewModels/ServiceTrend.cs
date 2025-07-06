using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
   public  class ServiceTrend
    {
        public string ServiceName { get; set; } = string.Empty;
        public double Ratio { get; set; } // % ratio only
    }
}
