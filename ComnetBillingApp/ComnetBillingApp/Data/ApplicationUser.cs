using ComnetBillingApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ComnetBillingApp.Data
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(30)]
        public string FirstName { get; set; } = string.Empty;
        [StringLength(30)]
        public string? MiddleName { get; set; }
        [StringLength(30)]
        public string LastName { get; set; } = string.Empty;
        [StringLength(150)]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string? FullName { get; set; }
        public DateTime CreatedDate { get; set; }

        [StringLength(450)]
        [ForeignKey("CreatedByUser")]
        public string? CreatedByUserId { get; set; }
        public int UserStatusId { get; set; }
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
        public int? StaffId { get; set; }
        public int ZoneId { get; set; }
        public int AccessLevelId { get; set; }
        public byte[]? Photo { get; set; }
        public AccessLevel? AccessLevel { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
        public Zone? Zone { get; set; }
        public UserStatus? UserStatus { get; set; }
        public Staff? Staff { get; set; }
    }

}
