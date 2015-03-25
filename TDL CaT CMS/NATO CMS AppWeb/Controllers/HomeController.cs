using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;

using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.HtmlControls;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomeController : CmsController
    {

       
        
        public HomeController(UnitOfWork unitOfWork):base(unitOfWork)
        {
        
        }
        
        [HttpGet]
        public ActionResult Index()
        {
            HomeGroupModel homeModel;
            try
            {
                homeModel = GetRepository<HomeGroupModel>().Get(0);
                homeModel.WelcomeMessage = ParseBBCode(homeModel.WelcomeMessage);
            }
            catch (EntityNotFoundException ex)
            {
              homeModel =  NewHomeModel();
            }

            return View(homeModel);
        }

        private HomeGroupModel NewHomeModel()
    {
        return new HomeGroupModel();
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
            HomeGroupModel homeModel = GetRepository<HomeGroupModel>().Get(0);
            return View(homeModel);
        }

        [HttpPost]
        public ActionResult Edit(HomeGroupModel model)
        {
            if (ModelState.IsValid)
            {
                GetRepository<HomeGroupModel>().Save(model);
            }
            return View("Edit", model);
        }

        public PartialViewResult AddLink(string linkText, string linkUrl)
        {
            var model = GetRepository<HomeGroupModel>().Get(0);
            if(!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    Id = 4,
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
            }
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", model);
        }

        public PartialViewResult RemoveLink(int linkID)
        {
            var model = GetRepository<HomeGroupModel>().Get(0);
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
