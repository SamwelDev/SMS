using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Installation
{
     public  class Assignmentschedule
    {
        [Key]
        public int Id { get; set; }
        public string ServiceNumber { get; set; } = $"C -{DateTime.Now:yyyyddMM}-{Guid.NewGuid().ToString()[..3]}";
        public string? TechnicianId { get; set; }
        public int SiteId { get; set; }


        public string? AprrovedById { get; set; } //Chief
        public DateTime? ApprovedDate { get; set; }
        public int? TeamlederId { get; set; }
        public int InstallationStatusId { get; set; } //deafult iwe "pending"
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public decimal EstimatedCost { get; set; }
        public DateTime? CompletionDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime Deadline { get; set; }
        public string? CompletionNote {  get; set; }



        //Navigation property
        public Site? Site { get; set; }
        public Staff? TeamLeader { get; set; }
        public InstallationStatus? InstallationStatus { get; set; }

        //Collection property
        public List<InstallationTeam>? InstalledTeams { get; set; } 
        public List<InstallationEquipment>? InstallationEquipments { get; set; }

    }
}
