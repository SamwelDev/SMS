using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.Models.Logs
{
    public  class AppLog
    {
        public long Id { get; set; }
        public DateTime LogDate { get; set; }

        [StringLength(450)]
        public string? UserId { get; set; }

        [StringLength(450)]
        public string? Title { get; set; }
        public int? AppLogTypeId { get; set; }
        public string? Description { get; set; }
        public string? ActionName { get; set; }
        public DateTime? LogTime { get; set; }
        [StringLength(250)]
        public string? Source { get; set; }

        [StringLength(250)]
        public string? Host { get; set; }
        public AppLogType? AppLogType { get; set; }
    }
}
