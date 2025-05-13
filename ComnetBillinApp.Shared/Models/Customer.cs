using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CustomerTypeId { get; set; }
        public string ContactPerson { get; set; } =string.Empty;
        public string? ContactPersonJobTitle { get; set; } 
        public string? PrimaryEmail { get; set; } 
        public string? SeconadaryEmail { get; set; } 
        public string? Website { get; set; } 
        public string? PrimaryPhone { get; set; }
        public string? SecondaryPhone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; } 
        public string? PostalCode { get; set; }
        public string? RecordedById { get; set; }
        public int? SurveyStatusId { get; set; }
        public DateTime RecordedDate { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Longitude { get; set; }

        public CustomerType? CustomerType { get; set; }
        public SurveyStatus? SurveyStatus { get; set; }

    }
}
