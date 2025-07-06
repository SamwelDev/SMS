using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels.SiteUpdate
{
  public  class ComplaintUpdate
    {
        public int ComplaintStatusId { get; set; }
        public string? ResolutionRemarks { get; set; }
        public DateTime ResolvedDate { get; set; } 
    }
}
