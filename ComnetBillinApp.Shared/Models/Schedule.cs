using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        [ForeignKey(nameof(CustomerSite))]
        public int? CustomersiteId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? SiteId { get; set; }
        public int? TeamLeaderId { get; set; }
        public int? SurveyStatusId { get; set; }

        public string? CreatedById { get; set; }

        public bool IsViewed { get; set; }
        public Site? Site { get; set; }
        public Customer? Customer { get; set; }
        public  CustomerSite? CustomerSite { get; set; }
        public Staff? TeamLeader { get; set; }
        public SurveyStatus? SurveyStatus { get; set; }
        public List<ScheduleTeam>? Team { get; set; }

    }
}
