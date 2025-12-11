using SitefinityWebApp.Mvc.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;
using Telerik.Sitefinity.Mvc;
using Telerik.Sitefinity.Modules.Pages.PropertyPersisters;
using Progress.Sitefinity.Renderer.Designers.Attributes;

namespace SitefinityWebApp.Mvc.Controllers
{
    [ControllerToolboxItem(Name = "RedesignMenu", Title = "Redesign Menu", SectionName = "Redesign")]
    public class RedesignMenuController : Controller
    {
        [Category("String Properties")]
        public string IslamiTitle { get; set; }

        [PropertyPersistence(PersistAsJson = true)]
        [DisplayName("Top Menu Links")]
        [TableView("Links: ")]
        public IList<RedesignLinkModel> TopLinks { get; set; } = new List<RedesignLinkModel>();

        public ActionResult Index()
        {
            var model = new RedesignMenuModel();

            model.IslamiTitle = this.IslamiTitle;

            foreach (var item in this.TopLinks)
            {
                RedesignViewModel redesignLinkViewModel = new RedesignViewModel();
                redesignLinkViewModel.title = item.title;
                redesignLinkViewModel.url = item.url;
                model.topLinks.Add(redesignLinkViewModel);
            }

            return View("Index", model);
        }

        public class RedesignLinkModel
        {
            [DisplayName("Title")]
            public string title { get; set; }
            [DisplayName("Url")]
            public string url { get; set; }
        }
    }
}
