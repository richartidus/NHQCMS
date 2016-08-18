using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Services.EntityServices;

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
        /// Builder for building <see cref="NationViewModel"/> objects.
        /// </summary>
        private NationViewModelBuilder _nationViewModelBuilder;

        /// <summary>
        /// Service for interacting with <see cref="Nation"/> entities.
        /// </summary>
        private NationService _nationService;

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
            _nationViewModelBuilder = new NationViewModelBuilder(unitOfWork);
            _nationService = new NationService(unitOfWork);
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>
        public ActionResult Index()
        {
            var nations = GetRepository<Nation>().Get()
                .Select(nation => _nationViewModelBuilder.WithDomainModel(nation).Build())
                .OrderBy(nation => nation.Name);

            return View("Index", nations);
        }

        /// <summary>
        /// Returns view with a form to create a new nation.
        /// </summary>
        /// <returns>View with a new nation form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            return View("New", _nationViewModelBuilder.Build());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public void Reinstate(int id)
        {
            var nationToReinstate = _nationService.Get(id, true);
            _nationService.Archive(nationToReinstate, false);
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
        /// Action for creating a new object of type <see cref="TEntity"/> in the data store
        /// </summary>
        /// <param name="model">Model containing details of new entity</param>
        /// <returns>Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult New([Bind(Exclude = "Id")] NationViewModel model)
        {
            ActionResult view = View(model);
            ValidateCommunitySelected(model);

            if (ModelState.IsValid)
            {
                using (var transaction = UnitOfWork.GetRepository<Nation>().BeginTransaction())
                {
                    try
                    {
                        var entity = ConvertToDomainModel(model);
                        _nationService.Save(entity);
                        _sharePointWebService.CreateDocumentOwnerWeb(entity);

                        transaction.Commit();
                        view = RedirectToAction("Index");
                    }
                    catch (ModelInvalidException exception)
                    {
                        ModelState.AddModelErrors(exception.ModelErrors);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                }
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
            var entity = _nationService.Get(id);
            var model = _nationViewModelBuilder.WithDomainModel(entity).Build();

            return View(model);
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
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var nationToUpdate = GetNationToUpdate(model);
                    _nationService.Save(nationToUpdate);
                    returnView = RedirectToAction("Index");
                }
                catch (ModelInvalidException exception)
                {
                    ModelState.AddModelErrors(exception.ModelErrors);
                }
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
            var entity = _nationService.Get(id);
            var model = _nationViewModelBuilder.WithDomainModel(entity).Build();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Archive(NationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = ConvertToDomainModel(model);
                _nationService.Archive(entity);
            }

            return RedirectToAction("Index");
        }
    }
}
