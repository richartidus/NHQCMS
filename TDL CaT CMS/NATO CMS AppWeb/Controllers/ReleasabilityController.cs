using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    [RequireSuperUser]
    public class ReleasabilityController : StandardMvcControllerBase<IReleasabilityRepository, ReleasabilityViewModel, Releasability, int>
    {
        /// <summary>
        /// Repository facade to use for data access.
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Create the controller with the passed repository facade.
        /// </summary>
        /// <param name="repositoryFacade">The RepositoryFacade to use for data access.</param>
        public ReleasabilityController(RepositoryFacade repositoryFacade) : base(repositoryFacade.ReleasabilityRepository)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        public ActionResult Index()
        {
            var releasabilities = _repositoryFacade.ReleasabilityRepository.Get()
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

            viewModel.CommunitiesList = CommunitiesToCheckableList(_repositoryFacade.CommunityRepository.Get().OrderBy(community => community.Name).ToList());
            viewModel.NationsList = NationsToCheckableList(_repositoryFacade.ParticipatingEntityRepository.Get<Nation>().OrderBy(nation => nation.Name).ToList());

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
                    var releasability = _repositoryFacade.ReleasabilityRepository.Get(model.Id);
                    ClearExistingCommunitiesAndNations(releasability);

                    //Set new name & communites and nations
                    releasability.Name = model.Name;

                    foreach (var community in model.CommunitiesList)
                    {
                        if (community.Checked)
                        {
                            var communityObject = _repositoryFacade.CommunityRepository.Get(community.Id);
                            releasability.Communities.Add(communityObject);
                        }
                    }

                    foreach (var nation in model.NationsList)
                    {
                        if (nation.Checked)
                        {
                            var nationObject = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>(nation.Id);
                            releasability.Nations.Add(nationObject);
                        }
                    }

                    _repositoryFacade.ReleasabilityRepository.Save(releasability);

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
        /// <param name="model">CommunityViewModel to convert</param>
        /// <returns>Community entity</returns>
        protected override Releasability ConvertToDomainModel(ReleasabilityViewModel viewModel)
        {
            var releasability = new Releasability(viewModel.Name, viewModel.Id)
            {
                Communities = new List<Community>(),
                Nations = new List<Nation>()
            };

            foreach (var community in viewModel.CommunitiesList)
            {
                if (community.Checked)
                {
                    var communityObject = _repositoryFacade.CommunityRepository.Get(community.Id);
                    releasability.Communities.Add(communityObject);
                }
            }

            foreach (var nation in viewModel.NationsList)
            {
                if (nation.Checked)
                {
                    var nationObject = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>(nation.Id);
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
            var model = new ReleasabilityViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                CommunitiesList = CommunitiesToCheckableList(_repositoryFacade.CommunityRepository.Get().OrderBy(community => community.Name).ToList()),
                NationsList = NationsToCheckableList(_repositoryFacade.ParticipatingEntityRepository.Get<Nation>().OrderBy(nation => nation.Name).ToList())
            };

            foreach (var community in entity.Communities)
            {
                model.CommunitiesList.First(listItem => listItem.Id == community.Id).Checked = true;
            }

            foreach (var nation in entity.Nations)
            {
                model.NationsList.First(listItem => listItem.Id == nation.Id).Checked = true;
            }

            return model;
        }

        /// <summary>
        /// Convert passed communities to a list of CheckableListTableViewModel
        /// </summary>
        /// <param name="communities">The communities to convert</param>
        /// <returns>List of CheckableListTableViewModel for use in views</returns>
        private List<CheckableListTableViewModel> CommunitiesToCheckableList(List<Community> communities)
        {
            var checkableList = new List<CheckableListTableViewModel>();

            foreach (var community in communities)
            {
                checkableList.Add(new CheckableListTableViewModel
                {
                    Id = community.Id,
                    Label = community.Name,
                    Checked = false
                });
            }

            return checkableList;
        }

        /// <summary>
        /// Convert passed nations to a list of LinkedCheckableListTableViewModel
        /// </summary>
        /// <param name="nations">The nations to convert</param>
        /// <returns>List of LinkedCheckableListTableViewModel for use in views</returns>
        private List<LinkedCheckableListTableViewModel> NationsToCheckableList(List<Nation> nations)
        {
            var checkableList = new List<LinkedCheckableListTableViewModel>();

            foreach (var nation in nations)
            {
                checkableList.Add(new LinkedCheckableListTableViewModel
                {
                    Id = nation.Id,
                    LinkedId = nation.CommunityId,
                    Label = nation.Name,
                    Checked = false
                });
            }

            return checkableList;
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
