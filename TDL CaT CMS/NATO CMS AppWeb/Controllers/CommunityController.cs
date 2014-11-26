using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    [RequireSuperUser]
    public class CommunityController : Controller
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Create the controller with the passed repository
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public CommunityController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        public ActionResult Index()
        {
            var communities = _repositoryFacade.CommunityRepository.Get();
            var view = View("Index", communities);
            
            return view;
        }

        /// <summary>
        /// Get the new community view
        /// </summary>
        /// <returns>View with form to create a new community</returns>
        public ActionResult New()
        {
            return View("New");
        }

        /// <summary>
        /// Create a new community using POST data
        /// </summary>
        /// <param name="model">Model the form will bind to</param>
        /// <returns>The same form if model is invalid or redirect to index</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]CommunityViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var community = ConvertToEntity(model);
                    _repositoryFacade.CommunityRepository.Save(community);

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
        /// Returns a view for updating a community matching the supplied Id
        /// </summary>
        /// <param name="id">Id of entity</param>
        /// <returns></returns>
        public ActionResult Update(int id)
        {
            ActionResult view;

            try
            {
                var community = _repositoryFacade.CommunityRepository.Get(id);
                view = View("Update", community);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates the Community within the database
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(CommunityViewModel model)
        {
            var community = ConvertToEntity(model);

            ActionResult returnView = View(community);

            if (ModelState.IsValid)
            {
                try
                {
                    _repositoryFacade.CommunityRepository.Save(community);
                    returnView = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnView;
        }

        /// <summary>
        /// Converts a CommunityViewModel to a Community entity
        /// </summary>
        /// <param name="model">CommunityViewModel to convert</param>
        /// <returns>Community entity</returns>
        private static Community ConvertToEntity(CommunityViewModel model)
        {
            var community = new Community(model.Name, model.Id);

            return community;
        }
    }
}
