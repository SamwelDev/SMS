using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Installation
{
    public class InstallationTeam
    {
        [Key]
        public int Id { get; set; }
        public int AssignmentScheduleId { get; set; }
        public int StaffId { get; set; }

        public int InstallationRoleId { get; set; }

        //Navigation property
        public Assignmentschedule? Assignmentschedule { get; set; }
        public Staff? Technician { get; set; }
        public InstallationRole? Role { get; set; }
    }
}
