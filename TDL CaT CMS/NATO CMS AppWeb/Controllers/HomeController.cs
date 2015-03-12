using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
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

        private IHomeGroupModelRepository m_repo = new MockHomeContentRepository();
        
        [HttpGet]
        public ActionResult Index()
        {
            HomeGroupModel HomeModel = m_repo.Get(0);
            HomeModel.WelcomeMessage = ParseBBCode(HomeModel.WelcomeMessage);
            return View(HomeModel);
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
            HomeGroupModel homeModel = m_repo.Get(0);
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
            var model = m_repo.Get(0);
            if(!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    LinkId = 4,
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
            }
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", model);
        }

        public PartialViewResult RemoveLink(int linkID)
        {
            var model = m_repo.Get(0);
            var link = model.QuickLinks.Find(m => m.LinkId == linkID);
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

    public class MockHomeContentRepository : IHomeGroupModelRepository
    {
        
        //prob gonna use
        
        public void Save(HomeGroupModel entity)
        {
           //
        }

        //prob not gonna use

        public void Delete(int id)
        {
            throw new System.NotImplementedException();
        }

        //gets all prob not gonna use

        public IEnumerable<HomeGroupModel> Get(bool includeArchived = false)
        {
            throw new System.NotImplementedException();
        }

       

        //might use  Get(x=> x.Group.Id = groupId);

        public IEnumerable<HomeGroupModel> Get(System.Linq.Expressions.Expression<System.Func<HomeGroupModel, bool>> filter, bool includeArchived = false)
        {
            throw new System.NotImplementedException();
        }

        //prob will use
        public HomeGroupModel Get(int id)
        {

            var welcomeMessage = "Hello\r\nWorld[b]Hi There![/b]";

            var HomeModel = new HomeGroupModel()
            {
                GroupId = id,
                WelcomeMessageHeader = "Welcome",
                WelcomeMessage = welcomeMessage,
                QuickLinks = new List<HomeGroupLinkModel>()
              {
                  new HomeGroupLinkModel(){LinkId = 1,DisplayText = "Link Text 1",RedirectLink = "http://google.com"},
                  new HomeGroupLinkModel(){LinkId = 2,DisplayText = "Link Text 2", RedirectLink = "http://borwell.com"},
                  new HomeGroupLinkModel(){LinkId = 3,DisplayText = "Link Text 3", RedirectLink = "http://www.worc.ac.uk"}
              }
            };
            return HomeModel;
        }

        //probably won't use
        #region not used hopefully
        public void Archive(int id)
        {
            throw new System.NotImplementedException();
        }

        public Data.ITransaction BeginTransaction()
        {
            throw new System.NotImplementedException();
        }

        public void Dispose()
        {
            throw new System.NotImplementedException();
        }
        #endregion

     
    }

}
