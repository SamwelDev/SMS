using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Logs
{
   public  class SignInLog : Log
    {
        public string BrowserName { get; set; } = string.Empty;
        public string UserAgent {  get; set; } = string.Empty;
        public string IpAdrress { get; set; } = string.Empty;
        public DateTime? LogoutTime { get; set; }
    }
}
