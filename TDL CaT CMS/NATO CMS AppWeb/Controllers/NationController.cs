using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Nation views
    /// </summary>
    public class NationController : StandardMvcControllerBase<INationRepository,NationViewModel,Nation,int>
    {
        
        /// <summary>
        /// Repository this controller will use to get community information
        /// </summary>
        private readonly ICommunityRepository m_communityRepository = default(ICommunityRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="nationRepository">Repository to use</param>
        /// <param name="communityRepository">Repository to use for community data</param>
        public NationController(INationRepository nationRepository, ICommunityRepository communityRepository):base(nationRepository)
        {
            m_communityRepository = communityRepository;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            var nations = PrimaryRepository.Get().Select(nation => new NationViewModel() {
                Id = nation.Id,
                Name = nation.Name,
                Abbreviation = nation.Abbreviation,
                ShortAbbreviation = nation.ShortAbbreviation,
                CommunityName = nation.Community.Name
            }).OrderBy(nation => nation.Name);
            return View("Index", nations);
        }

        /// <summary>
        /// Returns view with a form to create a new nation.
        /// </summary>
        /// <returns>View with a new nation form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NationViewModel();

            model.Communities = GetCommunitiesList(model.CommunityId);

            return View("New", model);
        }


        /// <summary>
        /// Returns edit view for Nation matching supplied Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);           
            try
            {
                var nation = PrimaryRepository.Get(id);

                var model = ConvertToViewModel(nation);

                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               return view;
        }

        protected override NationViewModel ConvertToViewModel(Nation nation)
        {
            var model = new NationViewModel()
            {
                Id = nation.Id,
                Name = nation.Name,
                Abbreviation = nation.Abbreviation,
                ShortAbbreviation = nation.ShortAbbreviation,
                CommunityId = nation.CommunityId
            };

            model.Communities = new SelectList(m_communityRepository.Get(), "Id", "Name", model.CommunityId);
            return model;
        }

        /// <summary>
        /// Updates a Nation.
        /// </summary>
        /// <param name="model">Submitted view model.</param>
        /// <returns>View with errors or redirection to index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NationViewModel model)
        {
            model.Communities = GetCommunitiesList(model.CommunityId);

            ActionResult returnView = View(model);

            if(ModelState.IsValid)
            {
                var nation = ConvertToDomainModel(model);

                try
                {
                    PrimaryRepository.Save(nation);
                    returnView = RedirectToAction("Index");
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return returnView;
        }

        /// <summary>
        /// Converts a NationViewModel to a Nation model.
        /// </summary>
        /// <param name="model">The ViewModel to convert from.</param>
        /// <returns>The resulting Nation model.</returns>
        protected override Nation ConvertToDomainModel(NationViewModel model)
        {
            var nation = new Nation(model.Name, model.Id);
            nation.Abbreviation = model.Abbreviation;
            nation.ShortAbbreviation = model.ShortAbbreviation;
            nation.CommunityId = model.CommunityId;

            return nation;
        }

        /// <summary>
        /// Get a SelectList of communities
        /// </summary>
        /// <param name="initialSelection">The option to be selected by default</param>
        /// <returns>A SelectList of communities</returns>
        private SelectList GetCommunitiesList(int initialSelection = 0)
        {
            var communityList = new SelectList(m_communityRepository.Get(), "Id", "Name", initialSelection);
            return communityList;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("index");
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected override ActionResult PrepareNewView(NationViewModel model)
        {
            model.Communities = GetCommunitiesList(model.CommunityId);
            return View(model);
        }
    }
}