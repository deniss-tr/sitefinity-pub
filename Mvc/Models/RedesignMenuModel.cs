
using System.Collections.Generic;

namespace SitefinityWebApp.Mvc.Models
{
    public class RedesignMenuModel
    {
        public string IslamiTitle { get; set; }

        public List<RedesignViewModel> topLinks { get; set; } = new List<RedesignViewModel>();
    }

    public class RedesignViewModel
    {
        public string title { get; set; }
        public string url { get; set; }
    }
}
