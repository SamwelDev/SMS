using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class AccountingDetail
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }

        [ForeignKey(nameof(PaymentTermId))]
        public int PaymentTermId { get; set; }

        [ForeignKey(nameof(PaymentModelId))]
        public int PaymentModelId { get; set; }
        [ForeignKey(nameof(InvoicingSystemModeId))]
        public int InvoicingSystemModeId { get; set; } // prepaid,postpaid

        public bool VATTaxable { get; set; }
        public bool ExciseDutyEligible { get; set; }
        public string? ReferenceNumber { get; set; }
        public decimal MonthlyAmount { get; set; }
        public decimal InstallationAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public bool IsApproved { get; set; }

        [Required(ErrorMessage = "Please select a staff member.")]
        [ForeignKey(nameof(StaffTitleId))]
        public int StaffTitleId { get; set; }
        public string? ApprovedBy { get; set; }

        public Customer? Customer { get; set; }

    }
}
