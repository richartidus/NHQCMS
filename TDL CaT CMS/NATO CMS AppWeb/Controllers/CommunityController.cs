using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Net;
using System.Web.Mvc;
using System.Linq;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    [RequireSuperUser]
    public class CommunityController : StandardMvcControllerBase<ICommunityRepository, CommunityViewModel, Community, int>
    {
        /// <summary>
        /// Repository for the controller
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Create the controller with the passed repository
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public CommunityController(RepositoryFacade repositoryFacade) : base(repositoryFacade.CommunityRepository)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        public ActionResult Index()
        {
            var communities = _repositoryFacade.CommunityRepository.Get()
                .Select(community => new CommunityViewModel
                {
                    Id = community.Id,
                    Name = community.Name
                })
                .OrderBy(community => community.Name);
            
            return View("Index", communities);;
        }

        /// <summary>
        /// Creates a view with a blank form to create a new Classification.
        /// </summary>
        /// <returns>View with a blank new form.</returns>
        public ActionResult New()
        {
            return View("New", new CommunityViewModel());
        }

        /// <summary>
        /// Prepares the New view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareNewView(CommunityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful New action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(CommunityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Update view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareUpdateView(CommunityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Update action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(CommunityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Delete view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareDeleteView(CommunityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Delete action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(CommunityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Converts a CommunityViewModel to a Community entity.
        /// </summary>
        /// <param name="viewModel">CommunityViewModel to convert.</param>
        /// <returns>Community entity.</returns>
        protected override Community ConvertToDomainModel(CommunityViewModel viewModel)
        {
            var community = new Community(viewModel.Name, viewModel.Id);
            return community;
        }

        /// <summary>
        /// Converts a community entity to a CommunityViewModel.
        /// </summary>
        /// <param name="entity">Entity to convert.</param>
        /// <returns>View model of converted entity.</returns>
        protected override CommunityViewModel ConvertToViewModel(Community entity)
        {
            var viewModel = new CommunityViewModel
            {
                Id = entity.Id,
                Name = entity.Name
            };

            return viewModel;
        }
    }
}
