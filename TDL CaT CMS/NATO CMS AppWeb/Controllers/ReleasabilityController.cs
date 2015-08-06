using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    [RequireSuperUser]
    public class ReleasabilityController : StandardMvcControllerBase<ReleasabilityViewModel, Releasability>
    {
        public ReleasabilityController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        public ActionResult Index()
        {
            var releasabilities = GetRepository<Releasability>().Get()
                .Select(releasability => new ReleasabilityViewModel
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

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            viewModel.Members = releasabilityMembersHelper.PopulateCommunityNations(viewModel.Members, GetCurrentUser().Nationality);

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

                    //Set new name & communities and nations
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

            foreach (var community in viewModel.Members.CommunitiesList)
            {
                if (community.Checked)
                {
                    var communityObject = GetRepository<Community>().Get(community.Id);
                    releasability.Communities.Add(communityObject);
                }
            }

            foreach (var nation in viewModel.Members.NationsList)
            {
                if (nation.Checked)
                {
                    var nationObject = GetRepository<Nation>().Get(nation.Id);
                    releasability.Nations.Add(nationObject);
                }
            }

            return releasability;
        }

        /// <summary>
        /// Converts a Classification entity to a ReleasabilityViewModel.
        /// </summary>
        /// <param name="entity">The entity to convert from.</param>
        /// <returns>Classification view model.</returns>
        protected override ReleasabilityViewModel ConvertToViewModel(Releasability entity)
        {
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());

            var model = new ReleasabilityViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetCurrentUser().Nationality)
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
