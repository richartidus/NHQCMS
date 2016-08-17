using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    [RequireSuperUser]
    public class CommunityController : StandardMvcControllerBase<CommunityViewModel, Community>
    {
        /// <summary>
        /// Service for interaction with <see cref="Community"/> entities.
        /// </summary>
        private readonly CommunityService _communityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityController"/> class.
        /// </summary>
        /// <param name="logger">Logger used to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public CommunityController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _communityService = new CommunityService(unitOfWork);
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var communities = UnitOfWork.GetRepository<Community>().Get()
                .Select(community => new CommunityViewModel(community))
                .OrderBy(community => community.Name);

            return View("Index", communities);
        }

        /// <summary>
        /// Creates a view with a blank form to create a new Classification.
        /// </summary>
        /// <returns>View with a blank new form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New", new CommunityViewModel());
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">View model containnig detailst to create the new <see cref="Community"/> from.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New(CommunityViewModel viewModel)
        {
            ActionResult result = View(viewModel);
            if (ModelState.IsValid)
            {
                try
                {
                    _communityService.Save(viewModel.ToDomainModel());
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the view for archiving a <see cref="Community"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Community"/> to archive. </param>
        /// <returns>Confirmation view to archive the requested <see cref="Community"/>.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var unarchivedCommunity = _communityService.Get(id);

            return View(new CommunityViewModel(unarchivedCommunity));
        }

        /// <summary>
        /// Returns all archived <see cref="Community"/> entities within a view.
        /// </summary>
        /// <returns>All archived <see cref="Community"/> entities within a view.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedCommunities = _communityService
                .GetArchivedEntities()
                .Select(archivedCommunity => new CommunityViewModel(archivedCommunity));

            return View(archivedCommunities);
        }

        /// <summary>
        /// Returns a view for reinstating a <see cref="Community"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Community"/> to reinstate.</param>
        /// <returns>View for reinstating a <see cref="Community"/>.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var archivedCommunity = _communityService.Get(id, true);

            return View(new CommunityViewModel(archivedCommunity));
        }

        /// <summary>
        /// Processes a request to reinstate a specified <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Community"/> to reinstate.</param>
        /// <returns>Redirect to Archived view on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(CommunityViewModel viewModel)
        {
            var community = _communityService.Get(viewModel.Id, true);
            _communityService.Archive(community, false);

            return RedirectToAction("Archived");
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

        /// <summary>
        /// Post back action for adding a new <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>Back to the Index page if the operation was successful. If not, the New page is shown
        /// once more, with model errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult New(CommunityViewModel viewModel)
        {
            return SaveCommunity(viewModel);
        }

        /// <summary>
        /// Post back action for updating an existing <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>Back to the Index page if the operation was successful. If not, the Update page is shown
        /// once more, with model errors.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult Update(CommunityViewModel viewModel)
        {
            return SaveCommunity(viewModel);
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
            var community = default(Community);
            try
            {
                community = UnitOfWork.GetRepository<Community>().Get(viewModel.Id);
                community.Name = viewModel.Name;
                community.Abbreviation = viewModel.Abbreviation;
            }
            catch (EntityNotFoundException)
            {
                community = new Community(viewModel.Name, viewModel.Abbreviation, viewModel.Id);
            }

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
        /// Save the community, returning the result of the operation.
        /// </summary>
        /// <param name="viewModel">View model containing new or existing community to update.</param>
        /// <returns>Result of the save operation.</returns>
        private ActionResult SaveCommunity(CommunityViewModel viewModel)
        {
            ActionResult returnResult = View(viewModel);
            var domainModel = ConvertToDomainModel(viewModel);
            try
            {
                _communityService.Save(domainModel);
                returnResult = RedirectToAction("Index");
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }

            return returnResult;
        }
    }
}
