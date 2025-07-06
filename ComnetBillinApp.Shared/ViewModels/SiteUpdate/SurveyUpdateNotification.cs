using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels.SiteUpdate
{
    class SurveyUpdateNotification
    {
        public int SiteId { get; set; }
        public string PreviousStatus { get; set; } = "";
        public string? NewStatus { get; set; }
        public DateTime UpdateTime { get; set; }
        public string? TeamLeaderName { get; set; }
        public string? Location { get; set; } 
    }
}
