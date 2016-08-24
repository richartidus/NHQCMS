using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    [RequireSuperUser]
    public class ReleasabilityController : CmsController
    {
        /// <summary>
        /// Service for interacting with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly ReleasabilityService _releasabilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _releasabilityService = new ReleasabilityService(unitOfWork);
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var releasabilities = GetRepository<Releasability>().GetDisplayableReleasabilities()
                .Select(
                    releasability => new ReleasabilityViewModel
                    {
                        Id = releasability.Id,
                        Name = releasability.Name
                    })
                .OrderBy(releasability => releasability.Name);

            return View("Index", releasabilities);
        }

        /// <summary>
        /// Gets the New view.
        /// </summary>
        /// <returns>View containing the New page.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var viewModel = new ReleasabilityViewModel();

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());
            viewModel.Members = releasabilityMembersHelper.PopulateCommunityNations(viewModel.Members);

            return View("New", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Releasability"/> entity.
        /// </summary>
        /// <param name="viewModel">View model containing details for the new <see cref="Releasability"/>.</param>
        /// <returns>Redirect to Index on success.</returns>
        public ActionResult New(ReleasabilityViewModel viewModel)
        {
            var domainModel = ConvertToDomainModel(viewModel);
            _releasabilityService.Save(domainModel);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retrieves the view for updating a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> to update.</param>
        /// <returns>The view for updating a <see cref="Releasability"/>.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            var releasabilityToUpdate = GetRepository<Releasability>().Get(id);
            var viewModel = ConvertToViewModel(releasabilityToUpdate);

            return View(viewModel);
        }

        /// <summary>
        /// Updates the Releasability within the database
        /// </summary>
        /// <param name="model">View model the form will bind to</param>
        /// <returns>Redirect to index on success, view with errors otherwise</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ReleasabilityViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var releasability = GetRepository<Releasability>().Get(model.Id);
                    ClearExistingCommunitiesAndNations(releasability);

                    // Set new name & communities and nations
                    releasability.Name = model.Name;

                    foreach (var community in model.Members.CommunitiesList)
                    {
                        if (community.Checked)
                        {
                            var communityObject = GetRepository<Community>().Get(community.Id);
                            releasability.Communities.Add(communityObject);
                        }
                    }

                    foreach (var nation in model.Members.NationsList)
                    {
                        if (nation.Checked)
                        {
                            var nationObject = GetRepository<Nation>().Get(nation.Id);
                            releasability.Nations.Add(nationObject);
                        }
                    }

                    _releasabilityService.Save(releasability);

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
        /// Return the view for showing all archived <see cref="Releasability"/> entities.
        /// </summary>
        /// <returns>View for showing all archived <see cref="Releasability"/> entities.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedReleasabilities = GetRepository<Releasability>()
                .Get(true)
                .Where(releasability => releasability.Archived == true)
                .Select(releasabilty => new ReleasabilityViewModel()
                {
                    Id = releasabilty.Id,
                    Name = releasabilty.Name
                });

            return View(archivedReleasabilities);
        }

        /// <summary>
        /// Gets a view for archiving a <see cref="Releasability"/> entity.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> entity to archive.</param>
        /// <returns>View for archiving a <see cref="Releasability"/> entity.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var unarchivedReleasability = GetRepository<Releasability>().Get(id);
            var viewModel = ConvertToViewModel(unarchivedReleasability);

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="Releasability"/> to archive.</param>
        /// <returns>Redirects to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ReleasabilityViewModel viewModel)
        {
            var domainModel = ConvertToDomainModel(viewModel);
            _releasabilityService.Archive(domainModel, true);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Return the view for reinstating a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Releasability"/> to reinstate.</param>
        /// <returns>View for reinstating a <see cref="Releasability"/>.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var releasabilityToReinstate = _releasabilityService.Get(id, true);
            var viewModel = ConvertToViewModel(releasabilityToReinstate);

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Releasability"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details of the <see cref="Releasability"/> to update.</param>
        /// <returns>Redirect to Archived on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ReleasabilityViewModel viewModel)
        {
            var releasabilityToReinstate = GetRepository<Releasability>().Get(viewModel.Id, true);
           _releasabilityService.Archive(releasabilityToReinstate, false);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Converts a ReleasabilityViewModel to a Releasability entity
        /// </summary>
        /// <param name="viewModel">ReleasabilityViewModel to convert</param>
        /// <returns>Releasability entity</returns>
        private Releasability ConvertToDomainModel(ReleasabilityViewModel viewModel)
        {
            var releasability = new Releasability(viewModel.Name, viewModel.Id)
            {
                Communities = new List<Community>(),
                Nations = new List<Nation>()
            };

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());
            releasabilityMembersHelper.AddCheckedCommunitiesToReleasability(
                releasability,
                viewModel.Members.CommunitiesList);
            releasabilityMembersHelper.AddCheckedNationsToReleasability(releasability, viewModel.Members.NationsList);

            return releasability;
        }

        /// <summary>
        /// Converts a Classification entity to a ReleasabilityViewModel.
        /// </summary>
        /// <param name="entity">The entity to convert from.</param>
        /// <returns>Classification view model.</returns>
        private ReleasabilityViewModel ConvertToViewModel(Releasability entity)
        {
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                GetRepository<Community>(),
                GetRepository<Nation>());

            var model = new ReleasabilityViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel())
            };

            foreach (var community in entity.Communities)
            {
                model.Members.CommunitiesList.First(listItem => listItem.Id == community.Id).Checked = true;
            }

            foreach (var nation in entity.Nations)
            {
                model.Members.NationsList.First(listItem => listItem.Id == nation.Id).Checked = true;
            }

            return model;
        }

        /// <summary>
        /// Removes any existing communities and/or nations from a releasability model.
        /// </summary>
        /// <param name="releasability">The releasability object to remove from.</param>
        private void ClearExistingCommunitiesAndNations(Releasability releasability)
        {
            foreach (var community in releasability.Communities.ToList())
            {
                releasability.Communities.Remove(community);
            }

            foreach (var nation in releasability.Nations.ToList())
            {
                releasability.Nations.Remove(nation);
            }
        }
    }
}
