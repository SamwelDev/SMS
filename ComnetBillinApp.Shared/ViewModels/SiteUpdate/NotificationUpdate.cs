using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels.SiteUpdate
{
    public record NotificationUpdate(string Type, string Title, string Message, DateTime Timestamp);
}
