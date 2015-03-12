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
        
        public ActionResult Index()
        {
            HomeGroupModel HomeModel = m_repo.Get(0);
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
            var HomeModel = new HomeGroupModel()
            {
                GroupId = id,
                WelcomeMessageHeader = "Welcome",
                WelcomeMessage = "<h1>This is a header</h1> <p>Sed ut perspiciatis unde omnis iste natus</p><p> error sit voluptatem accusantium doloremque laudantium, totam rem aperiam,</p> <p>eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet, consectetur, adipisci velit, sed quia non numquam eius modi tempora incidunt ut labore et dolore magnam aliquam quaerat voluptatem. Ut enim ad minima veniam, quis nostrum exercitationem ullam corporis suscipit laboriosam, nisi ut aliquid ex ea commodi consequatur? Quis autem vel eum iure reprehenderit qui in ea voluptate velit esse quam nihil molestiae consequatur, vel illum qui dolorem eum fugiat quo voluptas nulla pariatur?</p>",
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
