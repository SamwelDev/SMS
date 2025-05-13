using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class ScheduleTeam
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ScheduleId { get; set; }

        public Schedule? Schedule { get; set; }
    }
}
