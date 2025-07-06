using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Logs
{
   public  class LoginLog : AppLog
    {
        public string BrowserName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public DateTime? LogoutTime { get; set; }
    }
}
