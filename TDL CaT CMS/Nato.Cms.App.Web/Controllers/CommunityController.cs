using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.Communities;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Community actions
    /// </summary>
    public class CommunityController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="Community"/> entities.
        /// </summary>
        private readonly ICommunityService _communityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityController"/> class.
        /// </summary>
        /// <param name="logger">Logger used to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="communityService">Service for interaction with <see cref="Community"/> entities.</param>
        public CommunityController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ICommunityService communityService)
            : base(logger, unitOfWork)
        {
            _communityService = communityService
                ?? throw new ArgumentNullException(nameof(communityService), "Cannot be null.");
        }

        /// <summary>
        /// Default action
        /// </summary>
        /// <returns>View with all communities listed</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var communities = _communityService.Get()
                .Select(community => new CommunityItemViewModel(community))
                .OrderBy(community => community.Name);

            var viewModel = new CommunityViewModel(communities)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Creates a view with a blank form to create a new Classification.
        /// </summary>
        /// <returns>View with a blank new form.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            return View("New", new CommunityItemViewModel());
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">View model containnig detailst to create the new <see cref="Community"/> from.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(CommunityItemViewModel viewModel)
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
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedCommunity = _communityService.Get(id);

            return View(new CommunityItemViewModel(unarchivedCommunity));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="Community"/> to archive.</param>
        /// <returns>Redirects to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(CommunityItemViewModel viewModel)
        {
            var community = _communityService.Get(viewModel.Id);
            _communityService.Archive(community);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Returns all archived <see cref="Community"/> entities within a view.
        /// </summary>
        /// <returns>All archived <see cref="Community"/> entities within a view.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedCommunities = _communityService
                .GetArchivedEntities()
                .Select(archivedCommunity => new CommunityItemViewModel(archivedCommunity));

            return View(archivedCommunities);
        }

        /// <summary>
        /// Returns a view for reinstating a <see cref="Community"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Community"/> to reinstate.</param>
        /// <returns>View for reinstating a <see cref="Community"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedCommunity = _communityService.Get(id, true);

            return View(new CommunityItemViewModel(archivedCommunity));
        }

        /// <summary>
        /// Processes a request to reinstate a specified <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">Details of the <see cref="Community"/> to reinstate.</param>
        /// <returns>Redirect to Archived view on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(CommunityItemViewModel viewModel)
        {
            var community = _communityService.Get(viewModel.Id, true);
            _communityService.Archive(community, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Gets the view to update a <see cref="Community"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Community"/> to update.</param>
        /// <returns>Form to update the requested <see cref="Community"/>.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var community = _communityService.Get(id);

            return View(new CommunityItemViewModel(community));
        }

        /// <summary>
        /// Processes a request to update a <see cref="Community"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to update a <see cref="Community"/> with.</param>
        /// <returns>Redirect to index page on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        public ActionResult Update(CommunityItemViewModel viewModel)
        {
            ActionResult result = View(viewModel);

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCommunity = _communityService.Get(viewModel.Id);
                    viewModel.UpdateDomainModel(existingCommunity);
                    _communityService.Save(existingCommunity);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
            }

            return result;
        }
    }
}
