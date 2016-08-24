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
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    [RequireSuperUser]
    public class ReleasabilityController : StandardMvcControllerBase<ReleasabilityViewModel, Releasability>
    {
        public ReleasabilityController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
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
        /// Updates the Releasability within the database
        /// </summary>
        /// <param name="model">View model the form will bind to</param>
        /// <returns>Redirect to index on success, view with errors otherwise</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult Update(ReleasabilityViewModel model)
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

                    GetRepository<Releasability>().Save(releasability);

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
        /// Prepares the New view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareNewView(ReleasabilityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful New action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(ReleasabilityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Update view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareUpdateView(ReleasabilityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Update action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(ReleasabilityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares the Delete view.
        /// </summary>
        /// <param name="model">View model to use when preparing the view.</param>
        /// <returns>The requested view.</returns>
        protected override ActionResult PrepareDeleteView(ReleasabilityViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Actions to perform on a successful Delete action.
        /// </summary>
        /// <param name="model">View model to use when creating the result.</param>
        /// <returns>Redirect to Index page.</returns>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(ReleasabilityViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Converts a ReleasabilityViewModel to a Releasability entity
        /// </summary>
        /// <param name="viewModel">ReleasabilityViewModel to convert</param>
        /// <returns>Releasability entity</returns>
        protected override Releasability ConvertToDomainModel(ReleasabilityViewModel viewModel)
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
        protected override ReleasabilityViewModel ConvertToViewModel(Releasability entity)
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
