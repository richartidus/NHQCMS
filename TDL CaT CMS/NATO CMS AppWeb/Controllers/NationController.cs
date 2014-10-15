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
    public class NationController : StandardMvcControllerBase
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly INationRepository m_nationRepository = default(INationRepository);

        /// <summary>
        /// Repository this controller will use to get community information
        /// </summary>
        private readonly ICommunityRepository m_communityRepository = default(ICommunityRepository);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="nationRepository">Repository to use</param>
        /// <param name="communityRepository">Repository to use for community data</param>
        public NationController(INationRepository nationRepository, ICommunityRepository communityRepository)
        {
            m_nationRepository = nationRepository;
            m_communityRepository = communityRepository;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            var nations = m_nationRepository.Get().Select(nation => new NationViewModel() {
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
        /// Creates a new Nation.
        /// </summary>
        /// <param name="model">Nation model.</param>
        /// <returns>View with errors, or redirection to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]NationViewModel model)
        {
            ActionResult returnResult = View(model);
            
            if (ModelState.IsValid)
            {
                var nation = ConvertToEntity(model);

                try
                {
                    m_nationRepository.Save(nation);
                    returnResult = RedirectToAction("index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return returnResult;
        }

        /// <summary>
        /// Converts view model to entity
        /// </summary>
        /// <param name="model">View Model to convert</param>
        /// <returns>Nation entity</returns>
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
                var nation = m_nationRepository.Get(id);

                var model = new NationViewModel()
                {
                    Id=nation.Id,
                    Name = nation.Name,
                    Abbreviation = nation.Abbreviation,
                    ShortAbbreviation=nation.ShortAbbreviation,
                    CommunityId = nation.CommunityId
                };

                model.Communities = new SelectList(m_communityRepository.Get(), "Id", "Name", model.CommunityId);

                view = View(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               return view;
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
                var nation = ConvertToEntity(model);

                try
                {
                    m_nationRepository.Save(nation);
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
        private static Nation ConvertToEntity(NationViewModel model)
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
  
    }
}