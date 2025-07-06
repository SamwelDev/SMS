using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels.SiteUpdate
{
   public  class Notification
    {
        public string? Id { get; set; }
        public string Type { get; set; } = "Info";
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
        public string? RecipientId { get; set; } // For targeted notification
    }
}
