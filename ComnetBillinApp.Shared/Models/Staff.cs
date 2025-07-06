using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Staff
    {
        public int Id { get; set; }
        public string Name { get; set; }  =string.Empty;
        public int TechnicianTitleId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public byte[]? Photo { get; set; }

        public string ContactName { get; set; } = string.Empty;
        public string? ContactPersonPhone { get; set; }
        public string? RecordedById { get; set; }
        public int TechnicianStatusId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string? FullName { get; set; }

        public string? ApprovedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }

        public string? DeletedBy { get; set; }
        public bool IsDeleteApproved { get; set; }
        public DateTime? DeleteApprovedDate { get; set; }

        public string? DeleteApprovedBy { get; set; }
        public bool IsActive { get; set; } = true;
        public int? UserStatusId { get; set; }

       
        public UserStatus? UserStatus { get; set; }
        public TechnicianTitle? TechnicianTitle { get; set; }
        public TechnicianStatus? TechnicianStatus { get; set; }


    }
}
