using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Installation
{
   public  class InstallationEquipment
    {
        public int Id { get; set; }
        public int AssignmentscheduleId { get; set; }
        public string? ItemCode { get; set; } // i.e Fiber-50
        public int QuantityUsed { get; set; }

        //Navigation property
        public Assignmentschedule? Assignmentschedule { get; set; }
    }
}
