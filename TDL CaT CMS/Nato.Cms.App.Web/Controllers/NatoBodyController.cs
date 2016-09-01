using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller used for managing partcipating entities
    /// </summary>
    [RequireSuperUser]
    public class NatoBodyController : CmsController
    {
        /// <summary>
        /// Service to use when working with SharePoint <see cref="Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Service for interacting with <see cref="NatoBody"/> entities.
        /// </summary>
        private readonly NatoBodyService _natoBodyService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyController"/> class.
        /// </summary>
        /// <param name="logger">Logger for logging information.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public NatoBodyController(ILogger logger, UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
            : base(logger, unitOfWork)
        {
            _sharePointWebService = sharePointWebService;
            _natoBodyService = new NatoBodyService(unitOfWork);
        }

        /// <summary>
        /// Returns view for managing all Nato bodies
        /// </summary>
        /// <returns>Returns view with all </returns>
        public ActionResult Index()
        {
            var natoBodies =
                UnitOfWork.GetRepository<NatoBody>().Get()
                    .Select(m => new NatoBodyViewModel() { Id = m.Id, Name = m.Name, Abbreviation = m.Abbreviation });
            return View(natoBodies);
        }

        /// <summary>
        /// Returns a view for setting
        /// </summary>
        /// <returns>View for creating new </returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NatoBodyViewModel();
            return View(model);
        }

        /// <summary>
        /// Creates a new NATO body based on the view model supplied
        /// </summary>
        /// <param name="model">NATO body to create</param>
        /// <returns>View depending on action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")] NatoBodyViewModel model)
        {
            ActionResult view;
            AddValidationModelErrors(model);

            if (ModelState.IsValid)
            {
                using (var transaction = UnitOfWork.GetRepository<NatoBody>().BeginTransaction())
                {
                    try
                    {
                        var natoBody = new NatoBody(model.Name, model.Id)
                        {
                            Abbreviation = model.Abbreviation
                        };

                        UnitOfWork.GetRepository<NatoBody>().Save(natoBody);
                        _sharePointWebService.CreateDocumentOwnerWeb(natoBody);

                        transaction.Commit();
                        view = RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        view = View(model);
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                }
            }
            else
            {
                view = View(model);
            }

            return view;
        }

        /// <summary>
        /// Returns a view for editing a NATO body matching the specified id.
        /// </summary>
        /// <param name="id">Id of the <see cref="NatoBody"/> to update.</param>
        /// <returns>Page showing the success of the update operation.</returns>
        [HttpGet]
        public ActionResult Update(int id)
        {
            ActionResult view = default(ActionResult);

            try
            {
                var natoBody = UnitOfWork.GetRepository<NatoBody>().Get(id);
                var viewModel = new NatoBodyViewModel()
                {
                    Id = natoBody.Id,
                    Name = natoBody.Name,
                    Abbreviation = natoBody.Abbreviation,
                };
                view = View(viewModel);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }

            return view;
        }

        /// <summary>
        /// Carries out an update action with the supplied model
        /// </summary>
        /// <param name="model">Model to update</param>
        /// <returns>Depending on success a different action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NatoBodyViewModel model)
        {
            ActionResult returnResult;
            AddValidationModelErrors(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var natoBody = new NatoBody(model.Name, model.Id) { Abbreviation = model.Abbreviation };
                    UnitOfWork.GetRepository<NatoBody>().Save(natoBody);
                    returnResult = RedirectToAction("Index");
                }
                catch (Exception)
                {
                    returnResult = View(model);
                }
            }
            else
            {
                returnResult = View(model);
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for deleting the specified NATO Body
        /// </summary>
        /// <param name="id">Id of the NATO body to delete</param>
        /// <returns>Result of the action.</returns>
        [HttpGet]
        public ActionResult Delete(int id)
        {
            ActionResult returnView = default(ActionResult);

            try
            {
                var natoBody = UnitOfWork.GetRepository<NatoBody>().Get(id);
                var viewModel = new NatoBodyViewModel()
                {
                    Id = natoBody.Id,
                    Name = natoBody.Name,
                    Abbreviation = natoBody.Abbreviation,
                };

                returnView = View(viewModel);
            }
            catch (EntityNotFoundException)
            {
                returnView = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                var errorMessage = new ErrorAlertView()
                {
                    Description = "There was an error deleting the NATO body",
                    Message = ex.Message,
                    Title = "Delete Error",
                };

                returnView = errorMessage.ErrorViewResult;
            }

            return returnView;
        }

        /// <summary>
        /// Deletes the supplied models from the system views
        /// </summary>
        /// <param name="model">NATO body to delete</param>
        /// <returns>Result dependant on the view</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(NatoBodyViewModel model)
        {
            var returnView = default(ActionResult);

            try
            {
                UnitOfWork.GetRepository<NatoBody>().Archive(model.Id);
                returnView = RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                returnView = View(model);
            }

            return returnView;
        }

        /// <summary>
        /// Gets a list of all archived <see cref="NatoBody"/> entities.
        /// </summary>
        /// <returns>View containing all of the archived <see cref="NatoBody"/> entities. </returns>
        [HttpGet]
        public ActionResult Archived()
        {
            var archivedNatoBodies = _natoBodyService
                .GetArchivedEntities()
                .Select(natoBody => new NatoBodyViewModel(natoBody));

            return View(archivedNatoBodies);
        }

        /// <summary>
        /// Validate a <see cref="NatoBodyViewModel"/>, and attach <see cref="ModelState"/> errors if necessary.
        /// </summary>
        /// <param name="viewModel">View model to validate and populate modelstate with.</param>
        private void AddValidationModelErrors(NatoBodyViewModel viewModel)
        {
            var natoBodiesWithAbbreviations = UnitOfWork.GetRepository<NatoBody>()
                .Get(documentOwner => documentOwner.Abbreviation == viewModel.Abbreviation
                    && documentOwner.Id != viewModel.Id);

            var natoBodiesWithNames = UnitOfWork.GetRepository<NatoBody>()
                .Get(documentOwner => documentOwner.Name == viewModel.Name
                    && documentOwner.Id != viewModel.Id);

            if (natoBodiesWithAbbreviations.Any())
            {
                ModelState.AddModelError(
                    nameof(viewModel.Abbreviation),
                    $"A NATO Body with abbreviation {viewModel.Abbreviation} already exists.");
            }

            if (natoBodiesWithNames.Any())
            {
                ModelState.AddModelError(
                    nameof(viewModel.Name),
                    $"A NATO Body with name {viewModel.Name} already exists.");
            }
        }
    }
}
