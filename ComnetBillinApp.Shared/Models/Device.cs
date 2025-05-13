using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Device
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? Description { get; set; } 
        public int DeviceTypeId { get; set; }
        public string? RecordedById { get; set; }
        public DateTime RecordedDate { get; set; }

        public string? Desription { get; set; }
        public string? Tower { get; set; }
        public string? AccessPoint { get; set; }
        public string? IpAddress { get; set; }
        public string? MacAddress { get; set; }
        public string? UnitModel { get; set; }
        public string? AdditionalNotes { get; set; }
        public bool IsApproved { get; set; } = true;
        public Customer? Customer { get; set; }
        public DeviceType? DeviceType { get; set; }
    }
}
