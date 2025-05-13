using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class ApplicationPermission
    {
        public int Id { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public int ApplicationActionId { get; set; }
    }
}
