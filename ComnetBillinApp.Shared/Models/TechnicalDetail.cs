using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class TechnicalDetail
    {
        public int Id { get; set; }

        public int DeviceId { get; set; }
        public string? Desription { get; set; }
        public string? Tower { get; set; }
        public string? AccessPoint { get; set; } 
        public string? IpAddress { get; set; } 
        public string? MacAddress { get; set; } 
        public string? UnitModel { get; set; } 
        public string? AdditionalNotes { get; set; } 
        public bool IsApproved { get; set; }

        public Device? Device { get; set; }
       
    }
}
