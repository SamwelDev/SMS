using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class RolePermission
    {
        public int Id { get; set; }

        [StringLength(450)]
        public string ApplicationRoleId { get; set; } = string.Empty;
        public int ApplicationActionId { get; set; }
        public DateTime AssignedDate { get; set; }

        [StringLength(450)]
        public string? AssignedById { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ApprovedDate { get; set; }

        [StringLength(450)]
        public string? ApprovedByUserId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }

        [StringLength(450)]
        public string? DeletedByUserId { get; set; }
        public bool IsDeleteApproved { get; set; }
        public DateTime? DeleteApprovedDate { get; set; }

        [StringLength(450)]
        public string? DeleteApprovedByUserId { get; set; }

        public IdentityRole? ApplicationRole { get; set; }
        public ApplicationAction? ApplicationAction { get; set; }
    }
}
