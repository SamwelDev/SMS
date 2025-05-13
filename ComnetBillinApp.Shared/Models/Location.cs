using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Location
    {
        public int Id{ get; set; }   
        public string Name { get; set; } = string.Empty;
        public int ZoneId { get; set; }
        [Column(TypeName = "decimal(20,16)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(20,16)")]
        public decimal? Longitude { get; set; }

        public Zone? Zone { get; set; }
    }
}
