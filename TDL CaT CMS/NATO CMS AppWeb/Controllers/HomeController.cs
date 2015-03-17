using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.HtmlControls;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomeController : Controller
    {

        private IHomeGroupModelRepository m_repo;
        
        public HomeController(RepositoryFacade m_facade)
        {
            m_repo = m_facade.HomeGroupRepository;
        }
        
        [HttpGet]
        public ActionResult Index()
        {
            HomeGroupModel homeModel;
            try
            {
                homeModel = m_repo.Get(1);
                homeModel.WelcomeMessage = ParseBBCode(homeModel.WelcomeMessage);
            }
            catch (EntityNotFoundException ex)
            {
              homeModel =  NewHomeModel();
              m_repo.Save(homeModel);
            }

            return View(homeModel);
        }

        private HomeGroupModel NewHomeModel(Group group = null)
    {
        var newModel = new HomeGroupModel()
        {
            WelcomeMessageHeader = "Welcome",
            WelcomeMessage = "Welcome to the landing page",
            Group = group,
            QuickLinks = new List<HomeGroupLinkModel>()
        };
        return newModel;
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

        [HttpGet]
        public ActionResult Edit()
        {
            HomeGroupModel homeModel = m_repo.Get(1);
            return View(homeModel);
        }

        [HttpPost]
        public ActionResult Edit(HomeGroupModel model)
        {
            if (ModelState.IsValid)
            {
                m_repo.Save(model);
            }
            return View("Edit", model);
        }

        public PartialViewResult AddLink(string linkText, string linkUrl)
        {
            var model = m_repo.Get(1);
            if(!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
                m_repo.Save(model);
            }
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", model);
        }

        public PartialViewResult RemoveLink(int linkID)
        {
            var model = m_repo.Get(1);
            var link = model.QuickLinks.Find(m => m.Id == linkID);
            if(link != null)
            {
                model.QuickLinks.Remove(link);
            }
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", model);
        }

        private string ParseBBCode(string bbCode)
        {
            bbCode = bbCode.Replace("\r\n", "[br]");
            var parser = new BBCodeParser(new[]
                {
                    new BBTag("b", "<b>", "</b>"),
                    new BBTag("br", "<br/>",""),
                    new BBTag("i", "<span style=\"font-style:italic;\">", "</span>"), 
                    new BBTag("u", "<span style=\"text-decoration:underline;\">", "</span>"), 
                    new BBTag("code", "<pre class=\"prettyprint\">", "</pre>"), 
                    new BBTag("img", "<img src=\"${content}\" />", "", false, true), 
                    new BBTag("quote", "<blockquote>", "</blockquote>"), 
                    new BBTag("list", "<ul>", "</ul>"), 
                    new BBTag("*", "<li>", "</li>", true, false), 
                    new BBTag("url", "<a href=\"${href}\">", "</a>", new BBAttribute("href", ""), new BBAttribute("href", "href")), 
                });


            return parser.ToHtml(bbCode);
        }
        

    }

    
    

}
