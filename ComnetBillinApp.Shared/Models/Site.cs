using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public  class Site
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public string? Description { get; set; }
        public string? PlotNumber { get; set;}
        public string? Street { get; set; }
        public string? Shehia { get; set; }
        public string? District{ get; set; }
        public string? Region { get; set; }
        public string? RecordedById { get; set; }
        public DateTime RecordedDate { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Longitude { get; set; }
        public int? SiteStatusId { get; set; } // i.e default it will pending kwaajiri ya "Approval"
        public string? Surveyfindings { get; set; }
        public bool IsFeasible { get; set; }
        public string? ApprovedById { get; set; } //Chief engineer
        public DateTime ApprovedDate { get; set; }

        //Navigation Property
        public Customer? Customer { get; set; }
        public SiteStatus? SiteStatus { get; set; }

    }
}
