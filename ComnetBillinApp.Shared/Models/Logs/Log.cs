using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Logs
{
   public  class Log
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime? LogTime { get; set; }
        public int? LogTypeId { get; set; }
        public LogType? LogType { get; set; }
    }
}
