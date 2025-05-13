using ComnetBillingApp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
    public  class ActivityChecked
    {
        public Schedule? Schedule { get; set; }
       public  bool IsChecked { get; set; }

    }
}
