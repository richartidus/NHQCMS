using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    [RequireSuperUser]
    public class CommunityController : StandardMvcControllerBase<CommunityViewModel, Community>
    {
        public CommunityController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        public ActionResult Index()
        {
            var communities = UnitOfWork.GetRepository<Community>().Get()
                .Select(
                    community => new CommunityViewModel
                    {
                        Id = community.Id,
                        Name = community.Name,
                        Abbreviation = community.Abbreviation
                    })
                .OrderBy(community => community.Name);

            return View("Index", communities);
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
            var community = new Community(viewModel.Name, viewModel.Abbreviation, viewModel.Id);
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
                Name = entity.Name,
                Abbreviation = entity.Abbreviation
            };

            return viewModel;
        }

        /// <summary>
        /// Deletes a community if it is not a NATO community.
        /// </summary>
        /// <param name="model">Community to delete.</param>
        /// <returns>View containing result of deletion.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult Delete(CommunityViewModel model)
        {
            var result = default(ActionResult);

            var isNatoCommunity = GetRepository<Community>().Get(
                community =>
                    community.Id == model.Id &&
                    community.IsNatoCommunity)
                .Any();

            if (isNatoCommunity)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "This community is required by the system and cannot be deleted.");
                result = View("Delete", model);
            }
            else
            {
                result = base.Delete(model);
            }

            return result;
        }

        public override ActionResult New(CommunityViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToDomainModel(model);
                    GetRepository<Community>().Save(entity);
                    result = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    result = View(model);
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            else
            {
                result = View(model);
            }

            return result;
        }
    }
}
