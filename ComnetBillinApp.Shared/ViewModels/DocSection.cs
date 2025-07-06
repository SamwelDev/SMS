using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComnetBillingApp.Shared.ViewModels
{
  public   class DocSection
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = "";
        public string Icon { get; set; } = "";
        public List<string> Content { get; set; } = new();
        public string? ImageUrl { get; set; } = null; 
        public int Likes { get; set; } = 0;
        public int Dislikes { get; set; } = 0;
    }
}
