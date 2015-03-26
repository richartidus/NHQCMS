using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;

using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI.HtmlControls;
using Nato.Cms.Domain.Repositories;
using System;
using Nato.Cms.App.Web.Helpers;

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
                homeModel = GetRepository<HomeGroupModel>().Get(m => m.Group == null).FirstOrDefault();
            
                homeModel.WelcomeMessage = HomeViewHelper.ParseBBCode(homeModel.WelcomeMessage);
            }
            catch (NullReferenceException ex)
            {
              homeModel = HomeGroupModel.CreateInstance();
              GetRepository<HomeGroupModel>().Save(homeModel);
            }
            var viewModel = ConvertToViewModel(homeModel);
            return View(viewModel);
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
            var viewModel = ConvertToViewModel(GetRepository<HomeGroupModel>().Get(m => m.Group == null).FirstOrDefault());

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Edit(HomeGroupViewModel model)
        {
            var homeGroupRepo = GetRepository<HomeGroupModel>();
            var homeLinksRepo = GetRepository<HomeGroupLinkModel>();
            if (ModelState.IsValid)
            {
                var domainModel = model.ConvertToDomainModel();
                foreach (var link in domainModel.QuickLinks)
                {
                    homeLinksRepo.Save(link);
                }
                GetRepository<HomeGroupModel>().Save(domainModel);
            }
            return View("Edit", model);
        }

    
        [HttpGet]
        public PartialViewResult AddLink(string linkText, string linkUrl)
        {
            var model = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).First();
            if(!string.IsNullOrWhiteSpace(linkText) || !string.IsNullOrWhiteSpace(linkUrl))
            {
                var newLink = new HomeGroupLinkModel()
                {
                    DisplayText = linkText,
                    RedirectLink = linkUrl
                };
                model.QuickLinks.Add(newLink);
                GetRepository<HomeGroupModel>().Save(model);
            }

            var viewModel = ConvertToViewModel(model);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
        }

        [HttpGet]
        public PartialViewResult RemoveLink(int linkID)
        {
            GetRepository<HomeGroupLinkModel>().Delete(linkID);
            var domainModel = GetRepository<HomeGroupModel>().Get(m => m.GroupId == null).First();
            var viewModel = ConvertToViewModel(domainModel);
            return PartialView(@"~/Views/Shared/DisplayTemplates/_HomeGroupLinksPartial.cshtml", viewModel);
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
