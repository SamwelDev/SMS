using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Complaints
{
   public  class Complaint
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int? ScheduleId { get; set; }

        public string TicketNumber { get; set; } = string.Empty;
        public string Issue { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime SubmittedDate { get; set; } = DateTime.Now;
        public int? AssignedToId { get; set; }
        public int? ComplaintStatusId  { get; set; }

        // Navigation properties
        public Customer? Customer { get; set; }
        public Schedule? Schedule { get; set; }
        public Staff? AssignedTo { get; set; }
        public ComplaintStatus? ComplaintStatus { get; set; }

    }
}
