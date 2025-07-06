using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
    public  class InstallationNotification
    {
        public string? Type { get; set; } // Success, Progress, Warning
        public string? Title { get; set; }
        public string? Message { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
