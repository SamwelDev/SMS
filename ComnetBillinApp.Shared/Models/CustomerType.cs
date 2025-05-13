using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class CustomerType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Decription { get; set; }
    }
}
