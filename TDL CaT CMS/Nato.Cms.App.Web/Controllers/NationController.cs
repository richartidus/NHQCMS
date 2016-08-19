using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Nations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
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
        /// Builder for building <see cref="NationViewModel"/> objects.
        /// </summary>
        private readonly NationViewModelBuilder _nationViewModelBuilder;

        /// <summary>
        /// Builder for building <see cref="Nation"/> objects.
        /// </summary>
        private readonly NationDomainModelBuilder _nationDomainModelBuilder;

        /// <summary>
        /// Service for interacting with <see cref="Nation"/> entities.
        /// </summary>
        private readonly NationService _nationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationController"/> class.
        /// </summary>
        /// <param name="logger">Logger to log information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">SharePoint service for interaction with SharePoint.</param>
        public NationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _sharePointWebService = sharePointWebService;
            _nationViewModelBuilder = new NationViewModelBuilder(unitOfWork);
            _nationDomainModelBuilder = new NationDomainModelBuilder(unitOfWork);
            _nationService = new NationService(unitOfWork);
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>
        [HttpGet]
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

        /// <summary>
        /// Returns a view for reinstating a <see cref="Nation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Nation"/> to reinstate. </param>
        /// <returns>View for reinstating a <see cref="Nation"/>.</returns>
        [HttpGet]
        public ActionResult Reinstate(int id)
        {
            var nationToReinstate = _nationService.Get(id, true);

            return View(_nationViewModelBuilder.WithDomainModel(nationToReinstate).Build());
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="Nation"/>.
        /// </summary>
        /// <param name="viewModel">View model containing details to reinstate a <see cref="Nation"/>.</param>
        /// <returns>Redirect to archived success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(NationViewModel viewModel)
        {
            var nationToReinstate = _nationService.Get(viewModel.Id, true);
            _nationService.Archive(nationToReinstate);

            return RedirectToAction("Archived");
        }

        /// <summary>
        /// Action for creating a new object of type <see cref="TEntity"/> in the data store
        /// </summary>
        /// <param name="model">Model containing details of new entity</param>
        /// <returns>Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NationViewModel model)
        {
            ActionResult view = View(model);

            if (ModelState.IsValid)
            {
                using (var transaction = UnitOfWork.GetRepository<Nation>().BeginTransaction())
                {
                    try
                    {
                        var entity = _nationDomainModelBuilder.WithViewModel(model).Build();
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
        /// Returns a view for updating a <see cref="Nation"/>
        /// </summary>
        /// <param name="id">Id of the entity to update</param>
        /// <returns>View for updating a <see cref="Nation"/>.</returns>
        [HttpGet]
        public ActionResult Update(int id)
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
        public ActionResult Update(NationViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var nationToUpdate = _nationService.Get(model.Id);
                    var updatedNation = _nationDomainModelBuilder
                        .WithViewModel(model)
                        .WithDomainModel(nationToUpdate)
                        .Build();

                    _nationService.Save(updatedNation);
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
        /// Retrieves the view for archiving a <see cref="Nation"/>.
        /// </summary>
        /// <param name="id">Id of the <see cref="Nation"/> to archive.</param>
        /// <returns>View for archiving a <see cref="Nation"/>.</returns>
        [HttpGet]
        public ActionResult Archive(int id)
        {
            var entity = _nationService.Get(id);
            var model = _nationViewModelBuilder.WithDomainModel(entity).Build();

            return View(model);
        }

        /// <summary>
        /// Processes a request to archive a <see cref="Nation"/>.
        /// </summary>
        /// <param name="model">Model containing details of the <see cref="Nation"/> to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(NationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = _nationService.Get(model.Id);
                _nationService.Archive(entity);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Retrieve the view for viewing archived <see cref="Nation"/> entities.
        /// </summary>
        /// <returns>View for viewing archived <see cref="Nation"/> entities.</returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedNations = _nationService.GetArchivedEntities();
            var models = archivedNations.Select(nation =>
                _nationViewModelBuilder.WithDomainModel(nation).Build());

            return View(models);
        }

        /// <summary>
        /// Converts a NationViewModel to a Nation model.
        /// </summary>
        /// <param name="model">The ViewModel to convert from.</param>
        /// <returns>The resulting Nation model.</returns>
        private Nation ConvertToDomainModel(NationViewModel model)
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
    }
}
