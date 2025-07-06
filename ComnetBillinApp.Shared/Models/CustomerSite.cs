using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public   class CustomerSite
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public string SiteName { get; set; } = string.Empty;
        public string? TIN { get; set; }
        public string? SiteEmail { get; set; }
        public string? SitePhoneNumber { get; set; }
        public string? Region { get;set; }
        public string? District { get;set; }
        public string? shehia { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Longitude { get; set; }

        //Navigation property
        public Customer? Customer { get; set; }

    }
}
