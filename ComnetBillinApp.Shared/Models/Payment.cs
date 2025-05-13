using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public DateTime PaidDate { get; set; }
        public decimal Amount { get; set; }
        public string? RecordedBy {  get; set; }
        public string? RecievedBy { get; set; }
        public Bill? Bill { get; set; }
    }
}
