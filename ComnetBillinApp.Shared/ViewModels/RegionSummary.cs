using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
   public  class RegionSummary
    {
        public string Name { get; set; } = "";
        public int SiteCount { get; set; }
        public List<string> Distrcicts { get; set; } = new();
        public decimal Percentage { get; set; }
    }
}
