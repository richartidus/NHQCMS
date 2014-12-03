using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    [AllowAnonymous]
    [RequireAnonymous]
    public class RequestAccessController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var model = GetModelWithPopulatedSelectLists(new RequestAccessViewModel());

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RequestAccessViewModel model)
        {
            return View();
        }

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        public RequestAccessController(RepositoryFacade repositoryFacade)
        {
            m_repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Repositories to use for DB access
        /// </summary>
        private readonly RepositoryFacade m_repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private RequestAccessViewModel GetModelWithPopulatedSelectLists(RequestAccessViewModel model)
        {
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));
            model.Nations = new SelectList(m_repositoryFacade.NationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            //model.Services = new SelectList(m_repositoryFacade.ServiceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            //model.NatoRankTitles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

            return model;
        }
    }
}