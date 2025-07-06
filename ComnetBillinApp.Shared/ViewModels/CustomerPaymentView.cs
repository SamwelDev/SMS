using ComnetBillingApp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
    public class CustomerPaymentView
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? ServiceName { get; set; }
        public decimal TotalAmountPaid { get; set; }
        public decimal PaymentRatio { get; set; } //Ratio to all amount customers that he/she billed
    }
}
