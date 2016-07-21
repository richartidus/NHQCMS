using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Nation views
    /// </summary>
    [RequireSuperUser]
    public class NationController : CmsController
    {
        /// <summary>
        /// Service for working with SharePoint <see cref="Web"/>.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Has this been disposed
        /// </summary>
        private bool m_disposed;

        public NationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _sharePointWebService = sharePointWebService;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>
        public ActionResult Index()
        {
            var nations = GetRepository<Nation>().Get(true)
                .Select(
                    nation => new NationViewModel
                    {
                        Id = nation.Id,
                        Name = nation.Name,
                        Abbreviation = nation.Abbreviation,
                        ShortAbbreviation = nation.ShortAbbreviation,
                        CommunityNames = nation.Communities.Select(community => community.Name),
                        IsArchived = nation.Archived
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
            var communities = GetRepository<Community>().Get();
            model.Communities = CheckableListTableHelpers.EntitiesToCheckableList(communities, community => community.Name);

            return View("New", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public void Reinstate(int id)
        {
            var nationToReinstate = GetRepository<Nation>().Get(nation => nation.Id == id, true)
                .FirstOrDefault();
            nationToReinstate.Archived = false;
            GetRepository<Nation>().Save(nationToReinstate);
        }

        /// <summary>
        /// convert to NationViewModel
        /// </summary>
        /// <param name="nation"></param>
        /// <returns></returns>
        protected NationViewModel ConvertToViewModel(Nation nation)
        {
            var model = new NationViewModel
            {
                Id = nation.Id,
                Name = nation.Name,
                Abbreviation = nation.Abbreviation,
                ShortAbbreviation = nation.ShortAbbreviation,
                Communities = GetCommunitiesListForViewModel(nation)
            };

            return model;
        }

        /// <summary>
        /// Retrieve the list of communities for a view model, derived from a domain model.
        /// </summary>
        /// <param name="nation">Nation to retrieve communities from.</param>
        /// <returns>List of communities for a view model, derived from a domain model.</returns>
        private IEnumerable<CheckableListTableViewModel> GetCommunitiesListForViewModel(Nation nation)
        {
            var communities = GetRepository<Community>().Get();
            var checkedListTable = CheckableListTableHelpers.EntitiesToCheckableList(communities, community => community.Name);
            foreach (var checkedListItem in checkedListTable)
            {
                if (nation.Communities.Any(community => community.Id == checkedListItem.Id))
                {
                    checkedListItem.Checked = true;
                }
            }

            return checkedListTable;
        }

        /// <summary>
        /// Converts a NationViewModel to a Nation model.
        /// </summary>
        /// <param name="model">The ViewModel to convert from.</param>
        /// <returns>The resulting Nation model.</returns>
        protected Nation ConvertToDomainModel(NationViewModel model)
        {
            var nation = new Nation(model.Name, model.Id)
            {
                Abbreviation = model.Abbreviation,
                ShortAbbreviation = model.ShortAbbreviation,
                Communities = ConvertCommunitiesListToDomainModel(model.Communities)
            };

            return nation;
        }

        /// <summary>
        /// Retrieve all of the <see cref="Community"/> entities that have been selected within the view model.
        /// </summary>
        /// <param name="communityViewModels">View models containing which communities have been selected.</param>
        /// <returns>All of the communities that have been selected within the view model.</returns>
        private ICollection<Community> ConvertCommunitiesListToDomainModel(IEnumerable<CheckableListTableViewModel> communityViewModels)
        {
            var communities = new List<Community>();
            var communityRepo = GetRepository<Community>();
            if (communityViewModels != null)
            {
                foreach (var communityViewModel in communityViewModels)
                {
                    if (communityViewModel.Checked)
                    {
                        var community = communityRepo.Get(communityViewModel.Id);
                        communities.Add(community);
                    }
                }
            }

            return communities;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected RedirectToRouteResult PrepareNewActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("index");
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected ActionResult PrepareNewView(NationViewModel model)
        {
            return View(model);
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected RedirectToRouteResult PrepareUpdateActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares a view for updating an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected ActionResult PrepareUpdateView(NationViewModel model)
        {
            return View(model);
        }

        protected ActionResult PrepareArchiveView(NationViewModel model)
        {
            var nation = GetRepository<Nation>().Get(model.Id);
            model.CommunityNames = nation.Communities.Select(community => community.Name);

            return View(model);
        }

        protected RedirectToRouteResult PrepareArchiveActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Action for creating a new object of type <see cref="TEntity"/> in the data store
        /// </summary>
        /// <param name="model">Model containing details of new entity</param>
        /// <returns>Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult New([Bind(Exclude = "Id")] NationViewModel model)
        {
            ActionResult view;
            ValidateCommunitySelected(model);

            if (ModelState.IsValid)
            {
                using (var transaction = UnitOfWork.GetRepository<Nation>().BeginTransaction())
                {
                    try
                    {
                        CheckForNameCollisions(model);
                        var entity = ConvertToDomainModel(model);
                        GetRepository<Nation>().Save(entity);

                        _sharePointWebService.CreateDocumentOwnerWeb(entity);

                        transaction.Commit();
                        view = PrepareNewActionSuccessRedirect(model);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        view = PrepareNewView(model);
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                }
            }
            else
            {
                view = PrepareNewView(model);
            }

            return view;
        }

        /// <summary>
        /// Validate that a <see cref="Community"/> has been selected within the view model, and add
        /// <see cref="ModelState"/> errors if not.
        /// </summary>
        /// <param name="model">View model containing information provided from the view.</param>
        private void ValidateCommunitySelected(NationViewModel model)
        {
            if (model == null || model.Communities.All(community => community.Checked == false))
            {
                ModelState.AddModelError(nameof(model.Communities), "A nation must have at least one Community associated.");
            }
        }

        /// <summary>
        /// Check if the nation already exists in the system
        /// </summary>
        /// <param name="model">Data back from the view</param>
        private void CheckForNameCollisions(NationViewModel model)
        {
            // Return a Nation if the Nations name is already in the database
            var nationAlreadyExistsByName = GetRepository<Nation>().Get(true)
                .Where(nation => nation.Name == model.Name).FirstOrDefault();

            // Return a Nation if the nations abbreviation already exists in the database
            var nationAlreadyExistsByAbbreviation = GetRepository<Nation>().Get(true)
                .Where(nation => nation.Abbreviation == model.Abbreviation).FirstOrDefault();

            // Return a Nation if the nations short abbrevisation already exists in the database
            var nationAlreadyExistsByShortAbbreviation = GetRepository<Nation>().Get(true)
                .Where(nation => nation.ShortAbbreviation == model.ShortAbbreviation).FirstOrDefault();

            if (nationAlreadyExistsByName != null)
            {
                throw new ArgumentException(
                    string.Format(
                        "Nation {0} already exists",
                        nationAlreadyExistsByName.Name));
            }

            if (nationAlreadyExistsByAbbreviation != null)
            {
                throw new ArgumentException(
                    string.Format(
                        "The abbreviation {0} is already in use by the nation {1}",
                        nationAlreadyExistsByAbbreviation.Abbreviation,
                        nationAlreadyExistsByAbbreviation.Name));
            }

            if (nationAlreadyExistsByShortAbbreviation != null)
            {
                throw new ArgumentException(
                    string.Format(
                        "The short abbreviation {0} is already in use by the nation {1}",
                        nationAlreadyExistsByShortAbbreviation.ShortAbbreviation,
                        nationAlreadyExistsByShortAbbreviation.Name));
            }
        }

        /// <summary>
        /// Returns a view for updating an entity
        /// </summary>
        /// <param name="id">Id of the entity to update</param>
        /// <returns></returns>
        [HttpGet]
        public virtual ActionResult Update(int id)
        {
            ActionResult view;
            try
            {
                var entity = GetRepository<Nation>().Get(id);
                var model = ConvertToViewModel(entity);
                view = PrepareUpdateView(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return view;
        }

        /// <summary>
        /// Updates an entity matching the id of the supplied view model with the new values supplied in the model
        /// </summary>
        /// <param name="model">Model with updated values</param>
        /// <returns>Action result appropriate to the result of the action</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Update(NationViewModel model)
        {
            ActionResult returnView;
            ValidateCommunitySelected(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var nationToUpdate = GetNationToUpdate(model);
                    GetRepository<Nation>().Save(nationToUpdate);
                    returnView = PrepareUpdateActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    returnView = PrepareUpdateView(model);
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            else
            {
                returnView = PrepareUpdateView(model);
            }

            return returnView;
        }

        /// <summary>
        /// Retrieve the <see cref="Nation"/> to update, constructed from a view model.
        /// </summary>
        /// <param name="model">View model containing information to update the entity with.</param>
        /// <returns><see cref="Nation"/> to update, constructed from a view model.</returns>
        private Nation GetNationToUpdate(NationViewModel model)
        {
            var nationToUpdate = GetRepository<Nation>().Get(model.Id);
            nationToUpdate.Name = model.Name;
            nationToUpdate.Abbreviation = model.Abbreviation;
            nationToUpdate.ShortAbbreviation = model.ShortAbbreviation;

            foreach (var community in nationToUpdate.Communities.ToList())
            {
                nationToUpdate.Communities.Remove(community);
            }

            nationToUpdate.Communities = ConvertCommunitiesListToDomainModel(model.Communities);

            return nationToUpdate;
        }

        [HttpGet]
        public virtual ActionResult Archive(int id)
        {
            ActionResult view;
            var model = default(NationViewModel);

            try
            {
                var entity = GetRepository<Nation>().Get(id);
                model = ConvertToViewModel(entity);

                view = PrepareArchiveView(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                view = PrepareArchiveView(model);
            }

            return view;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Archive(NationViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToDomainModel(model);
                    GetRepository<Nation>().Archive(entity.Id);

                    view = PrepareArchiveActionSuccessRedirect(model);
                }
                catch (EntityNotFoundException)
                {
                    view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    view = PrepareArchiveView(model);
                }
            }
            else
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Disposes of the object
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (m_disposed)
            {
                return;
            }

            if (disposing)
            {
                GetRepository<Nation>().Dispose();
            }

            m_disposed = true;
            base.Dispose(disposing);
        }
    }
}
