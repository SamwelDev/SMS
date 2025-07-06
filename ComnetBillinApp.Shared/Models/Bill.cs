using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Bill
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal AmountDue { get; set; }
        public DateTime DueDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public int InvoicingSystemModeId { get; set; }
        public int PaymentModeId { get; set; }
        public bool IsPaid { get; set; }
        public string? RecordedById { get; set; }
        public DateTime RecordedDate { get; set; }

        //Navigation property
        public Customer? Customer { get; set; }
        public Service? Service { get; set; }
        public InvoicingSystemMode? InvoicingSystemMode { get; set;}
        public PaymentMode? PaymentMode { get; set; }
    }
}
