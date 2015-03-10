using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.UI.HtmlControls;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
            var HomeModel = GetHomeModelForGroup();

            

            return View(HomeModel);
        }

        private HomeGroupModel GetHomeModelForGroup()
        {
            var HomeModel = new HomeGroupModel()
            {
                WelcomeMessageHeader = "Welcome",
                WelcomeMessage = "<h1>This is a header</h1> <p>Sed ut perspiciatis unde omnis iste natus</p><p> error sit voluptatem accusantium doloremque laudantium, totam rem aperiam,</p> <p>eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem. Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur? Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum fugiat quo voluptas nulla pariatur?</p>",
                QuickLinks = new List<HomeGroupLinkModel>()
              {
                  new HomeGroupLinkModel(){DisplayText = "Link Text 1",RedirectLink = "http://google.com"},
                  new HomeGroupLinkModel(){DisplayText = "Link Text 2", RedirectLink = "http://borwell.com"},
                  new HomeGroupLinkModel(){DisplayText = "Link Text 3", RedirectLink = "http://www.worc.ac.uk"}
              }
            };
            return HomeModel;
        }

        public ActionResult TravelersInfo()
        {
            return View();
        }

        public ActionResult Disclaimer()
        {
            return View();
        }

        public ActionResult Error()
        {
            ViewBag.Error = Session["error"];
            return View();
        }
        public ActionResult EditHome()
        {
            var homeModel= GetHomeModelForGroup();
           

            return View(homeModel);
        }

    }
}
