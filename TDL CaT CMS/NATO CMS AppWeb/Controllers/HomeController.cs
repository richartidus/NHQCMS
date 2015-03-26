using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;

using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.HtmlControls;
using Nato.Cms.Domain.Repositories;
using System;

namespace Nato.Cms.App.Web.Controllers
{
    public class HomeController : CmsController
    {

       
        
        public HomeController(UnitOfWork unitOfWork):base(unitOfWork)
        {
        
        }
        
        [HttpGet]
        
        [HttpGet]
        public ActionResult Index()
        {
            HomeGroupModel homeModel;
            try
            {
                homeModel = m_repo.Get(m => m.Group == null).FirstOrDefault();
                var links = l_repo.Get(m => m.Id == homeModel.Id) as ICollection<HomeGroupLinkModel>;
                homeModel.QuickLinks = links;
            
                homeModel.WelcomeMessage = ParseBBCode(homeModel.WelcomeMessage);
            }
            catch (NullReferenceException ex)
            {
              homeModel = NewHomeModel();
              m_repo.Save(homeModel);
            }
            var viewModel = ConvertToViewModel(homeModel);
            return View(viewModel);
        }

        /// <summary>
        /// Create a new Home Model
        /// </summary>
        /// <param name="group">Group to be attributed to the Home Model</param>
        /// <returns>New Home Group Model</returns>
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
            var viewModel = ConvertToViewModel(m_repo.Get(m => m.Group == null ).FirstOrDefault());
         
            return View(viewModel);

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

        [HttpPost]
        public ActionResult Edit(HomeGroupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var domainModel = model.ConvertToDomainModel();
                var links = domainModel.QuickLinks;
                m_repo.Save(domainModel);
                foreach (var link in links)
                {
                    l_repo.Save(link);
                }
           
            }
            return View("Edit", model);
        }

        /// <summary>
        /// Add a quicklink to the model
        /// </summary>
        /// <param name="linkText">Display text of the new quicklink</param>
        /// <param name="linkUrl">Link Url of the new quicklink</param>
        /// <returns></returns>
        public PartialViewResult AddLink(string linkText, string linkUrl)
        {
            var model = m_repo.Get(m => m.Group == null).FirstOrDefault();
            if(!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
                m_repo.Save(model);
               foreach(var link in model.QuickLinks)
               {
                   l_repo.Save(link);
               }
            }
            var viewModel = ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Remove a quicklink from the model
        /// </summary>
        /// <param name="linkID">Id of the link to remove</param>
        /// <returns>Partial view, rendering the new quicklinks</returns>
        [HttpPost]
        public PartialViewResult RemoveLink(int linkID)
        {
            var model = m_repo.Get(m => m.Group == null).FirstOrDefault();
            var link = model.QuickLinks.FirstOrDefault(m => m.Id == linkID);
            l_repo.Delete(link.Id);
            //if(link != null)
            //{

            //    //model.QuickLinks.Remove(link);
            //    //foreach(var l in model.QuickLinks)
            //    //{
            //    //    l_repo.Delete(l.Id);
            //    //}
            //}
            var viewModel = ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        /// <summary>
        /// Parse bb code into renderable HTML
        /// </summary>
        /// <param name="bbCode">BBcode to parse</param>
        /// <returns>Renderable HTML, parsed from BBcode</returns>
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


        private HomeGroupViewModel ConvertToViewModel(HomeGroupModel homeModel)
        {
            var viewModel = new HomeGroupViewModel()
            {
                Id = homeModel.Id,
                GroupId = homeModel.GroupId,
                WelcomeMessage = homeModel.WelcomeMessage,
                WelcomeMessageHeader = homeModel.WelcomeMessageHeader
            };


            foreach(var link in homeModel.QuickLinks)
            {
                viewModel.QuickLinks.Add(new HomeGroupLinkViewModel()
                {
                    Id = link.Id,
                    RedirectLink = link.RedirectLink,
                    DisplayText = link.DisplayText
                });
            }

            return viewModel;
        }

    }

    
    

}
