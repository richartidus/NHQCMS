using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using CsvHelper;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.NTDLIP.Models.Builders;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller responsible NTDLIP main view.
    /// </summary>
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
    public class PlatformController : CmsController
    {
        /// <summary>
        /// Service for working with <see cref="Platform"/> entities.
        /// </summary>
        private readonly IPlatformService _platformService;

        /// <summary>
        /// Service for working with <see cref="Service"/> entities.
        /// </summary>
        private readonly IServiceService _serviceService;

        /// <summary>
        /// Service for working with <see cref="PlatformRole"/> entities.
        /// </summary>
        private readonly IPlatformRoleService _platformRoleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformController"/> class.
        /// </summary>
        /// <param name="logger"><see cref="ILogger"/> to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="platformService">Service for working with <see cref="Platform"/> entities.</param>
        /// <param name="serviceService">Service for working with <see cref="Service"/> entities.</param>
        /// <param name="platformRoleService">Service for working with <see cref="PlatformRole"/> entities.</param>
        public PlatformController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IPlatformService platformService,
            IServiceService serviceService,
            IPlatformRoleService platformRoleService)
            : base(logger, unitOfWork)
        {
            _platformService = platformService ?? throw new ArgumentNullException(nameof(platformService));
            _serviceService = serviceService ?? throw new ArgumentNullException(nameof(serviceService));
            _platformRoleService = platformRoleService ?? throw new ArgumentNullException(nameof(platformRoleService));
        }

        /// <summary>
        /// Index action for the controller.
        /// </summary>
        /// <returns><see cref="ActionResult"/> appropriate for the carried out action.</returns>
        [TdlCatGroupSideBar]
        public ActionResult Index()
        {
            MainViewModel model = CreateMainViewModel();

            var platforms = GetRepository<Platform>().Get();
            model.TableModels = ConvertDomainModelsToIndexViewModels(platforms);

            return View("../../NTDLIP/Views/Platform/Index", model);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="Platform"/> to update.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        public PartialViewResult UpdatePlatformModal(int id)
        {
            var viewModel = new UpdatePlatformModalViewModelBuilder(UnitOfWork, _platformService, _serviceService, _platformRoleService)
                .SetPlatform(_platformService.Get(id))
                .Build();

            return PartialView("../../NTDLIP/Views/Shared/_UpdatePlatformModal", viewModel);
        }

        /*==================================================================*/
        /* TODO: DataLink methods does not belong in the PlatformController */
        /*==================================================================*/

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        public PartialViewResult ViewDataLinksModal(int id)
        {
            var viewModel = _platformService.Get(id).DataLinks.Select(datalink => new DataLinkListItemViewModel
            {
                Id = datalink.Id,
                Name = datalink.DataLink.Name,
                StartYear = datalink.StartDate.Year,
                EndYear = datalink.EndDate.Year,
                Priority = datalink.DataLinkImplementationPriority.Name
            });

            return PartialView("../../NTDLIP/Views/DataLink/_ViewDataLinksModal", viewModel);
        }

        /*==================================================================*/
        /* TODO: DataLink methods does not belong in the PlatformController */
        /*==================================================================*/

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The <see cref="Platform"/> Id.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult EditDataLinksModal(int id)
        {
            var viewModel = _platformService.Get(id).DataLinks.Select(datalink => new UpdateDataLinkListItemViewModel
            {
                Id = datalink.Id,
                PlatformId = id,
                Name = datalink.DataLink.Name,
                StartYear = datalink.StartDate.Year,
                EndYear = datalink.EndDate.Year,
                Priority = datalink.DataLinkImplementationPriority.Name
            });

            return PartialView("../../NTDLIP/Views/DataLink/_EditDataLinksModal", viewModel);
        }

        /*==================================================================*/
        /* TODO: DataLink methods does not belong in the PlatformController */
        /*==================================================================*/

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/> with.
        /// </summary>
        /// <remarks>
        /// This method is used when a response is included.
        /// </remarks>
        /// <param name="id">The <see cref="Platform"/> Id.</param>
        /// <param name="response">A boolean to indicate whether a response is needed or not.</param>
        /// <param name="responseMessage">The response body.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult EditDataLinksModalWithResponse(int id, bool response, string responseMessage)
        {
            var viewModel = _platformService.Get(id).DataLinks.Select(datalink => new UpdateDataLinkListItemViewModel
            {
                Id = datalink.Id,
                PlatformId = id,
                Name = datalink.DataLink.Name,
                StartYear = datalink.StartDate.Year,
                EndYear = datalink.EndDate.Year,
                Priority = datalink.DataLinkImplementationPriority.Name,
                Response = response,
                ResponseMessage = responseMessage
            });

            return PartialView("../../NTDLIP/Views/DataLink/_EditDataLinksModal", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="Platform"/> to update.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        public PartialViewResult PlatformDetailsView(int id)
        {
            var viewModel = new UpdatePlatformModalViewModelBuilder(UnitOfWork, _platformService, _serviceService, _platformRoleService)
                .SetPlatform(_platformService.Get(id))
                .Build();

            return PartialView("../../NTDLIP/Views/Shared/_PlatformDetailsView", viewModel);
        }

        /// <summary>
        /// Convert view model to domain model and post it to the database.
        /// </summary>
        /// <param name="model">The view model to convert.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAntiForgeryToken]
        public ActionResult EditPlatform(PlatformDetailsViewModel model)
        {
            var builder = new UpdatePlatformModalViewModelBuilder(UnitOfWork, _platformService, _serviceService, _platformRoleService);
            var domainModel = builder
                .SetViewModel(model)
                .BuildDomainModel();


            _platformService.Save(domainModel);

            return default(ActionResult);
        }

        /// <summary>
        /// Function for deleting a <see cref="Platform"/>.
        /// </summary>
        /// <param name="model">The <see cref="PlatformDetailsViewModel"/>.</param>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAjaxAntiForgeryToken]
        public void Delete(PlatformDetailsViewModel model)
        {
            var platformRepo = GetRepository<Platform>();
            try
            {
                if (UserIsOfPlatformNation(model.Id))
                {
                    platformRepo.Delete(model.Id);
                    TempData["Message"] = new ProcessViewModelMessage(
                        MessageType.Success,
                        "Platform deleted successfully.");
                }
                else
                {
                    TempData["Message"] = new ProcessViewModelMessage(
                        MessageType.Error,
                        "Access Denied - Cannot delete platform.");
                }
            }
            catch (Exception ex)
            {
                var errorReference = Logger.LogUnhandledException(ex);
                TempData["Message"] = new ProcessViewModelMessage(
                    MessageType.Error,
                    string.Format(
                        "Error deleting platform. Please contact your administrator. Error Reference",
                        errorReference));
            }
        }

        /// <summary>
        /// Method for deleting a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Platform"/> to delete.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeletePlatform(int id)
        {
            _platformService.Delete(id);

            return default(ActionResult);
        }

        /// <summary>
        /// Return a view for adding a <see cref="DataLink"/> to the <see cref="Platform"/> model.
        /// </summary>
        /// <param name="model">Model to add the <see cref="DataLink"/> to.</param>
        /// <returns>View for the new <see cref="DataLink"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAjaxAntiForgeryToken]
        [TdlCatGroupSideBar]
        public PartialViewResult AddLink(PlatformDetailsViewModel model)
        {
            var partialView = default(PartialViewResult);
            var dataLinkRepo = GetRepository<DataLink>();
            try
            {
                var dataLink = dataLinkRepo.Get(model.AvailableDataLinkID);
                var dataLinkViewModel = ConvertDataLinkToViewModel(dataLink);
                RemoveMainViewEntryValidation();
                if (ModelState.IsValid)
                {
                    AddNewDataLinkToViewModel(model, dataLinkViewModel);
                    model.Message = new ProcessViewModelMessage(
                        MessageType.Success,
                        "Temporary Data Link Implementation Addition successful. Please save the platform to confirm.");
                    ModelState.Clear();
                }
            }
            catch (Exception ex)
            {
                var reference = Logger.LogUnhandledException(ex);
                model.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    "Error adding Data Link Implementation. Please contact your system administrator. Error Reference " +
                    reference);
            }

            var viewModel = AppendModelLists(model);
            TempData["Message"] = viewModel.Message;
            partialView = ReturnPartialForEditingOrCreation(viewModel);
            return partialView;
        }

        /// <summary>
        /// Delete a <see cref="DataLink"/> implementation.
        /// </summary>
        /// <param name="model">Model containing the <see cref="DataLink"/> implementation Id.</param>
        /// <param name="dataLinkToRemove"><see cref="DataLink"/> to delete.</param>
        /// <returns>View of <see cref="Platform"/> details.</returns>
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [HttpPost]
        [TdlCatGroupSideBar]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteLink(PlatformDetailsViewModel model, string dataLinkToRemove)
        {
            var referenceId = default(Guid);
            Guid.TryParse(dataLinkToRemove, out referenceId);
            if (referenceId != default(Guid))
            {
                model.DataLinks =
                    model.DataLinks.Where(link => link.ImplementationDetail.Reference != referenceId).ToList();
                if (model.Id != 0)
                {
                    // If it's not a new model.
                    model.Message = new ProcessViewModelMessage(
                        MessageType.Success,
                        "Temporary Data Link Implementation Deletion successful. Please save the platform to confirm deletion.");
                }
            }
            else
            {
                model.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    "Temporary Data Link Implementation Deletion failed. The referenced Data Link Implementation does not exist.");
            }

            var viewModel = AppendModelLists(model);
            TempData["Message"] = viewModel.Message;
            ModelState.Clear();

            return ReturnPartialForEditingOrCreation(viewModel);
        }

        /// <summary>
        /// Return the view for creating a new <see cref="Platform"/>.
        /// </summary>
        /// <returns>View for creating a new <see cref="Platform"/>.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        public ActionResult New()
        {
            var viewModel = NewPlatformDetailsViewModel();
            var user = GetCurrentUser();
            var nation = user.GetParticipatingEntity();

            if (DocumentOwnerIsNtdlipNATO(nation))
            {
                viewModel.Nation = "NATO";
            }
            else
            {
                viewModel.Nation = nation.Name;
            }

            viewModel.NationId = nation.Id;
            viewModel.DataLinks = new List<DataLinkViewModel>();
            return View("../../NTDLIP/Views/Platform/Add", viewModel);
        }

        /// <summary>
        /// Save the model when creating a new <see cref="Platform"/>.
        /// </summary>
        /// <param name="model">Model to save to the database.</param>
        /// <returns>View after saving.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAntiForgeryToken]
        public ActionResult New(PlatformDetailsViewModel model)
        {
            var returnView = default(ActionResult);
            var platformRepo = GetRepository<Platform>();
            RemoveDataLinkEntryValidation();
            if (ModelState.IsValid)
            {
                var domainModel = ConvertToDomainModel(model);
                platformRepo.Save(domainModel);
                returnView = RedirectToAction("Index");
            }
            else
            {
                var viewModel = AppendModelLists(model);
                returnView = View("../../NTDLIP/Views/Platform/Add", viewModel);
            }

            return returnView;
        }

        /// <summary>
        /// This is a function to determine whether the user is able to modify the <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The Id needed to determine whether the user is able to modify the <see cref="Platform"/>.</param>
        /// <returns>An integer, 1 = read, 2 = write.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        public int DetermineReadWriteStatus(int platformId)
        {
            int status = 0;
            if (PlatformExists(platformId))
            {
                PlatformDetailsViewModel model = new PlatformDetailsViewModel();
                model = GetDetailsViewModel(platformId);

                if (UserIsOfPlatformNation(model.Id) &&
                    CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipPlatformManagement))
                {
                    status = 2;
                }
                else
                {
                    status = 1;
                }
            }
            else
            {
                status = 0;
            }

            return status;
        }

        /// <summary>
        /// Returns the view for <see cref="Platform"/> details.
        /// </summary>
        /// <param name="platformId"><see cref="Platform"/> Id to retrieve <see cref="Platform"/>.</param>
        /// <returns>A <see cref="PartialViewResult"/> or a <see cref="HttpNotFoundResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar]
        public ActionResult ViewDetails(int platformId)
        {
            ActionResult result;
            if (PlatformExists(platformId))
            {
                PlatformDetailsViewModel model = GetDetailsViewModel(platformId);

                if (UserIsOfPlatformNation(model.Id) &&
                    CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipPlatformManagement))
                {
                    result = PartialView("../../NTDLIP/Views/Shared/_UpdatePlatformModal", model);
                }
                else
                {
                    result = PartialView("../../NTDLIP/Views/Shared/_PlatformDetailsView", model);
                }
            }
            else
            {
                result = HttpNotFound();
            }

            ModelState.Clear();
            return result;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar]
        public ActionResult Index(SearchBarViewModel model)
        {
            var actionResult = default(ActionResult);

            if (model.Submit == "Search")
            {
                actionResult = ReturnSearchAction(model);
            }
            else
            {
                actionResult = ReturnCsvExport(model);
            }

            return actionResult;
        }

        /// <summary>
        /// Return JSON object of a <see cref="DataLink"/> object.
        /// </summary>
        /// <param name="model">View model, provided by the view.</param>
        /// <param name="dataLinkRef">Guid refence of the object to get model data for.</param>
        /// <returns>JSON object containing the <see cref="DataLink"/> object.</returns>
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetModelDataLink(PlatformDetailsViewModel model, string dataLinkRef)
        {
            var reference = default(Guid);
            Guid.TryParse(dataLinkRef, out reference);
            var dataLink = model.DataLinks.Where(dl => dl.ImplementationDetail.Reference == reference).First();
            ModelState.Clear();
            return Json(
                new
                {
                    ID = dataLink.DataLinkId,
                    Name = dataLink.DataLinkName,
                    Priority = dataLink.ImplementationDetail.PriorityId,
                    StartYear = dataLink.ImplementationDetail.StartDate.ToString(),
                    EndYear = dataLink.ImplementationDetail.EndDate.ToString(),
                },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Return JSON object of a <see cref="DataLink"/> object. Used to Read only view - Needs to be refactored but has been left due to lack of time.
        /// </summary>
        /// <param name="platformId"><see cref="Platform"/> to link <see cref="DataLink"/> object to.</param>
        /// <param name="dataLinkId"><see cref="DataLink"/> object to find.</param>
        /// <returns>JSON object containing the <see cref="DataLink"/> object.</returns>
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetModelDataLinkReadOnly(int platformId, int dataLinkId)
        {
            var platform = GetRepository<Platform>().Get(platformId);
            var dataLink = platform.DataLinks.Where(dl => dl.DataLinkId == dataLinkId).First();
            ModelState.Clear();
            return Json(
                new
                {
                    ID = dataLink.Id,
                    Name = dataLink.DataLink.Name,
                    Priority = dataLink.DataLinkImplementationPriority.Name,
                    StartYear = dataLink.StartDate.Year.ToString(),
                    EndYear = dataLink.EndDate.Year.ToString(),
                },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Return a boolean value as to whether a <see cref="DocumentOwner"/> is NATO.
        /// </summary>
        /// <param name="platform"><see cref="DocumentOwner"/> to determine whether is NATO.</param>
        /// <returns>boolean value as to whether a <see cref="DocumentOwner"/> is NATO.</returns>
        public bool DocumentOwnerIsNtdlipNATO(DocumentOwner documentOwner)
        {
            var user = GetCurrentUser();
            var natoDocumentOwners = GetRepository<DocumentOwner>().GetNTDLIPNatoDocumentOwners();
            return natoDocumentOwners.Any(m => m.Id == documentOwner.Id);
        }

        /// <summary>
        /// Converts list of <see cref="Platform"/> domain models into view models for the index view.
        /// </summary>
        /// <param name="platforms">The <see cref="Platform"/>s to convert to a domain model.</param>
        /// <returns>A <see cref="PlatformDisplayTableViewModel"/>.</returns>
        private List<PlatformDisplayTableViewModel> ConvertDomainModelsToIndexViewModels(
            IEnumerable<Platform> platforms)
        {
            return platforms.Select(
                p =>
                    new PlatformDisplayTableViewModel
                    {
                        PlatformId = p.Id,
                        Nation = GetNationName(p),
                        Platform = p.Name,
                        Service = p.Service != null ? p.Service.Name : string.Empty,
                        Version = p.Version ?? string.Empty,
                        Role = p.Role != null ? p.Role.Name : string.Empty,
                        RetirementYear =
                            p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : string.Empty,
                        CanEdit = DetermineReadWriteStatus(p.Id)
                    }).OrderBy(p => p.Nation).ToList();
        }

        private string GetNationName(Platform platform)
        {
            var name = default(string);
            if (platform.Owner != null)
            {
                if (DocumentOwnerIsNtdlipNATO(platform.Owner))
                {
                    name = "NATO";
                }
                else
                {
                    name = platform.Owner.Name;
                }
            }

            return name;
        }

        /// <summary>
        /// Update and save the <see cref="Platform"/>, derived from a view model.
        /// </summary>
        /// <param name="model">View model to save the <see cref="Platform"/> from.</param>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAntiForgeryToken]
        private void UpdateAndSavePlatform(PlatformDetailsViewModel model)
        {
            var platform = GetRepository<Platform>().Get(model.Id);
            platform.Comment = model.Comment;
            platform.Name = model.Name;
            platform.PlatformRoleId = model.RoleId;
            platform.ServiceId = model.ServiceId;
            platform.OwnerId = model.NationId;
            platform.SourceReleaseDate = new DateTime(model.SourceReleaseDate, 1, 1);
            platform.RetirementDate = new DateTime(model.RetirementYear, 1, 1);
            platform.Version = model.Version;
            _platformService.Save(platform);
        }

        /// <summary>
        /// Create new <see cref="DataLinkImplementationDetail"/>s, where they are not already existing in the database.
        /// </summary>
        /// <param name="model">Model to create new <see cref="DataLink"/> implementations from.</param>
        private void CreateNewDataLinkImplementations(PlatformDetailsViewModel model)
        {
            var existingDataLinks = GetRepository<DataLinkImplementationDetail>().Get(m => m.PlatformId == model.Id);
            if (model.DataLinks != null)
            {
                foreach (var dataLinkViewModel in model.DataLinks)
                {
                    if (existingDataLinks.Where(dl => dl.Id == dataLinkViewModel.ImplementationDetail.Id).Count() == 0)
                    {
                        dataLinkViewModel.ImplementationDetail.PlatformId = model.Id;
                        SaveNewDataLinkImplementation(dataLinkViewModel.ImplementationDetail);
                    }
                }
            }
        }

        /// <summary>
        /// Create and save a new <see cref="DataLinkImplementationDetail"/>, constructed from a <see cref="DataLinkImplementationViewModel"/>.
        /// </summary>
        /// <param name="model">The model to take values from.</param>
        private void SaveNewDataLinkImplementation(DataLinkImplementationViewModel model)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            var platform = GetRepository<Platform>().Get(model.PlatformId);
            var dataLink = GetRepository<DataLink>().Get(model.DataLinkId);
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityId);
            var newDataLinkImplementation = new DataLinkImplementationDetail(platform, dataLink, priority)
            {
                StartDate = new DateTime(model.StartDate, 1, 1),
                EndDate = new DateTime(model.EndDate, 1, 1)
            };
            repo.Save(newDataLinkImplementation);
        }

        /// <summary>
        /// Update the existing <see cref="DataLinkImplementationDetail"/>, deleting or updating them as required.
        /// </summary>
        /// <param name="model">Model to update <see cref="DataLinkImplementationDetail"/>s for.</param>
        private void UpdateExistingDataLinkImplementations(PlatformDetailsViewModel model)
        {
            var dataLinkImplementationsForPlatform =
                GetRepository<DataLinkImplementationDetail>().Get(m => m.PlatformId == model.Id);
            foreach (var implementation in dataLinkImplementationsForPlatform)
            {
                if (model.DataLinks != null &&
                    model.DataLinks.Where(dl => dl.ImplementationDetail.Id == implementation.Id).Count() > 0)
                {
                    var viewModel =
                        model.DataLinks.Where(m => m.ImplementationDetail.Id == implementation.Id).FirstOrDefault();
                    if (viewModel != null)
                    {
                        UpdateDataLinkImplementation(implementation, viewModel.ImplementationDetail);
                    }
                }
                else
                {
                    DeleteDataLinkImplementation(implementation);
                }
            }
        }

        /// <summary>
        /// Deletes a <see cref="DataLinkImplementationDetail"/> within the database.
        /// </summary>
        /// <param name="detail"><see cref="DataLinkImplementationDetail"/> to delete.</param>
        private void DeleteDataLinkImplementation(DataLinkImplementationDetail detail)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            repo.Delete(detail.Id);
        }

        /// <summary>
        /// Updates a <see cref="DataLinkImplementationDetail"/> within the database, via the view model that is provided.
        /// </summary>
        /// <param name="detail"><see cref="DataLinkImplementationDetail"/> to update within the database.</param>
        /// <param name="viewModel">View Model to update <see cref="DataLinkImplementationDetail"/> for.</param>
        private void UpdateDataLinkImplementation(
            DataLinkImplementationDetail detail,
            DataLinkImplementationViewModel viewModel)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            detail.PriorityId = viewModel.PriorityId;
            detail.StartDate = new DateTime(viewModel.StartDate, 1, 1);
            detail.EndDate = new DateTime(viewModel.EndDate, 1, 1);
            repo.Save(detail);
        }

        /// <summary>
        /// Remove date validation, due to unwanted ids being placed within view.
        /// </summary>
        private void RemoveDataLinkEntryValidation()
        {
            ModelState.Remove("AvailableDataLinkID");
            ModelState.Remove("PriorityID");
            ModelState.Remove("StartYear");
            ModelState.Remove("EndYear");
        }

        /// <summary>
        /// Remove main view entry validation, to be used for submitting/editing a <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        private void RemoveMainViewEntryValidation()
        {
            ModelState.Remove("Name");
            ModelState.Remove("RoleID");
            ModelState.Remove("SourceReleaseDate");
            ModelState.Remove("RetirementYear");
        }

        /// <summary>
        /// Add a list of errors to the model state.
        /// </summary>
        /// <param name="errors">Errors to add to the model state.</param>
        /// <param name="key">Key of the model property.</param>
        private void AddModelErrors(ModelErrorCollection errors, string key)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(key, error.ErrorMessage);
            }
        }

        /// <summary>
        /// return the correct <see cref="PartialViewResult"/> for creation or editing.
        /// </summary>
        /// <param name="model">View model to determine the correct <see cref="PartialViewResult"/> from.</param>
        /// <returns>Correct <see cref="PartialViewResult"/>, depending on whether the <see cref="Platform"/> is being edited or created.</returns>
        private PartialViewResult ReturnPartialForEditingOrCreation(PlatformDetailsViewModel model)
        {
            var partialView = default(PartialViewResult);
            if (model.Id == 0)
            {
                partialView = PartialView("~/NTDLIP/Views/Platform/_DataLinks.cshtml", model);
            }
            else
            {
                partialView = PartialView("~/NTDLIP/Views/Platform/_EditDataLinks.cshtml", model);
            }

            return partialView;
        }

        /// <summary>
        /// Add a new <see cref="DataLinkImplementationDetail"/> to an existing view model.
        /// </summary>
        /// <param name="model">View model to add to.</param>
        /// <param name="dataLinkViewModel"><see cref="DataLinkViewModel"/> to add to the existing <see cref="PlatformDetailsViewModel"/>.</param>
        private void AddNewDataLinkToViewModel(PlatformDetailsViewModel model, DataLinkViewModel dataLinkViewModel)
        {
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityId);
            var implementation = NewDataLinkImplementationViewModel(0, model.StartYear, model.EndYear, priority);
            implementation.DataLinkId = model.AvailableDataLinkID;
            dataLinkViewModel.ImplementationDetail = implementation;
            if (model.DataLinks == null)
            {
                model.DataLinks = new List<DataLinkViewModel>();
            }

            model.DataLinks.Add(dataLinkViewModel);
        }

        /// <summary>
        /// Append <see cref="SelectList"/>s to the view model, for use in the view.
        /// </summary>
        /// <param name="model">Model to append lists to.</param>
        /// <returns>Model with <see cref="SelectList"/>s appended.</returns>
        private PlatformDetailsViewModel AppendModelLists(PlatformDetailsViewModel model)
        {
            var services = GetRepository<Service>().Get();
            var roles = GetRepository<PlatformRole>().Get();
            var dataLinks = GetRepository<DataLink>().Get();
            var priorities = GetRepository<DataLinkImplementationPriority>().Get();
            model.Services = new SelectList(services, "Id", "Name");
            model.Roles = new SelectList(roles, "Id", "Name");
            model.AvailableDataLinks = new SelectList(dataLinks, "Id", "Name");
            model.Priorities = new SelectList(priorities, "Id", "Name");
            if (model.DataLinks == null)
            {
                model.DataLinks = new List<DataLinkViewModel>();
            }

            return model;
        }

        /// <summary>
        /// Return a boolean value as to whether the System <see cref="User"/> is a Head of Delegate
        /// Of a nation responsible for a <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId"><see cref="Platform"/> Id, linking to a <see cref="Platform"/>.</param>
        /// <returns>Boolean value as to whether the System <see cref="User"/> is a Head of Delegate for the provided <see cref="Platform"/></returns>
        private bool UserIsOfPlatformNation(int platformId)
        {
            var platform = _platformService.Get(platformId);
            var platformNation = GetPlatformOwner(platform);

            return IsOfNationality(GetCurrentUser(), platformNation);
        }

        /// <summary>
        /// Return a boolean value as to whether the System <see cref="User"/> is of the same nationality as a <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="user">System <see cref="User"/> to check for nationality for.</param>
        /// <param name="owner"><see cref="DocumentOwner"/> to check for nationality for.</param>
        /// <returns>Boolean value as to whether the System <see cref="User"/> is of the same nationality as the provided <see cref="DocumentOwner"/>.</returns>
        private bool IsOfNationality(User user, DocumentOwner owner)
        {
            var isOfNationality = false;
            isOfNationality = user.GetParticipatingEntity().Id == owner.Id;

            return isOfNationality;
        }

        /// <summary>
        /// Retrieve the nation to whom the <see cref="Platform"/> belongs to.
        /// </summary>
        /// <param name="platform"><see cref="Platform"/> to find <see cref="DocumentOwner"/> for.</param>
        /// <returns><see cref="DocumentOwner"/> for the <see cref="Platform"/>.</returns>
        private DocumentOwner GetPlatformOwner(Platform platform)
        {
            var ownerId = platform.OwnerId;
            var documentOwnerRepo = GetRepository<DocumentOwner>();
            var documentOwner = documentOwnerRepo.Get(ownerId);
            return documentOwner;
        }

        /// <summary>
        /// Prepares the <see cref="ActionResult"/> to be a view with the <see cref="Platform"/>s returned by the search criteria.
        /// </summary>
        /// <param name="model">The model to create the <see cref="MainViewModel"/> from.</param>
        /// <returns>The index view.</returns>
        private ActionResult ReturnSearchAction(SearchBarViewModel model)
        {
            MainViewModel mainModel = CreateMainViewModel(model);
            var platforms = PlatformsMatchingSearchCriteria(model);
            mainModel.TableModels = ConvertDomainModelsToIndexViewModels(platforms);

            return View("../../NTDLIP/Views/Platform/Index", mainModel);
        }

        /// <summary>
        /// Prepates the <see cref="ActionResult"/> to be a csv with the platforms returned by the search criteria.
        /// </summary>
        /// <param name="model">The model to export as csv.</param>
        /// <returns>An <see cref="IEnumerable{Platform}"/>s.</returns>
        private ActionResult ReturnCsvExport(SearchBarViewModel model)
        {
            var platforms = PlatformsMatchingSearchCriteria(model);

            return GetCsvFileResultForPlatforms(platforms);
        }

        /// <summary>
        /// Prepares the controllers response for returning a csv file of the provided <see cref="Platform"/>s.
        /// </summary>
        /// <param name="platforms">The list of <see cref="Platform"/>s to assign to filedata.</param>
        /// <returns>A file.</returns>
        private FileContentResult GetCsvFileResultForPlatforms(IEnumerable<Platform> platforms)
        {
            var filedata = GetPlatformCsvByteData(platforms);
            AppendContentDispositionToHttpResponse();
            const string contentType = "text/csv";
            return File(filedata, contentType);
        }

        /// <summary>
        /// Returns a CSV of provided <see cref="Platform"/>s as byte data.
        /// </summary>
        /// <param name="platforms">The list of <see cref="Platform"/>s to stream.</param>
        /// <returns>Data necessary to build a file.</returns>
        private byte[] GetPlatformCsvByteData(IEnumerable<Platform> platforms)
        {
            using (var stream = new MemoryStream())
            {
                WritePlatformCsvToStream(platforms, stream);
                var filedata = stream.ToArray();

                return filedata;
            }
        }

        /// <summary>
        /// Writes the <see cref="Platform"/>s to the provided stream.
        /// </summary>
        /// <param name="platforms"><see cref="Platform"/>s to write to CSV.</param>
        /// <param name="stream">Stream to write CSV to.</param>
        private static void WritePlatformCsvToStream(IEnumerable<Platform> platforms, Stream stream)
        {
            using (var writer = new StreamWriter(stream))
            {
                var csv = new CsvWriter(writer);

                var requiredPlatformData = new List<object>();
                var index = 1;
                foreach (var platform in platforms.OrderBy(platform => platform.Owner.Name))
                {
                    foreach (var dataLinkImplementationDetail in platform.DataLinks)
                    {
                        var datalinkCsv = new
                        {
                            PlatformNumber = index,
                            Nation = platform.Owner.Name,
                            Service = platform.Service.Name,
                            Platform = platform.Name,
                            platform.Version,
                            RetirementYear =
                                platform.RetirementDate != null
                                    ? platform.RetirementDate.Value.Year.ToString()
                                    : string.Empty,
                            SourceReleaseYear = platform.SourceReleaseDate.Year,
                            platform.Comment,
                            DataLink = dataLinkImplementationDetail.DataLink.Name,
                            Priority = dataLinkImplementationDetail.DataLinkImplementationPriority.Name,
                            StartYear = dataLinkImplementationDetail.StartDate.Year,
                            EndYear = dataLinkImplementationDetail.EndDate.Year,
                        };

                        requiredPlatformData.Add(datalinkCsv);
                    }

                    index++;
                }

                csv.WriteRecords(requiredPlatformData);
            }
        }

        /// <summary>
        /// Appends the content disposition of the CSV file to the http response.
        /// </summary>
        private void AppendContentDispositionToHttpResponse()
        {
            var timeStamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            string filename = string.Format("{0} NTDLIP Data Export.csv", timeStamp);

            var contentDisposition = new System.Net.Mime.ContentDisposition
            {
                FileName = filename,
                Inline = true,
            };

            Response.AppendHeader("Content-Disposition", contentDisposition.ToString());
        }

        /// <summary>
        /// Creates the main model used in the view model.
        /// </summary>
        /// <returns>Created main view model.</returns>
        private MainViewModel CreateMainViewModel()
        {
            return CreateMainViewModel(new SearchBarViewModel());
        }

        /// <summary>
        /// Creates the <see cref="MainViewModel"/>.
        /// </summary>
        /// <param name="searchBarModel">Search bar model.</param>
        /// <returns>Created <see cref="MainViewModel"/>.</returns>
        private MainViewModel CreateMainViewModel(SearchBarViewModel searchBarModel)
        {
            AddSelectListDataToSearchModel(searchBarModel);
            MainViewModel mainModel = new MainViewModel()
            {
                SearchModel = searchBarModel,
                CanManagePlatforms =
                    CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipPlatformManagement),
                CanManageDataLinks =
                    CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipDataLinkManagement)
            };
            return mainModel;
        }

        /// <summary>
        /// Return boolean value indicating whether a <see cref="Platform"/> exists.
        /// </summary>
        /// <param name="platformId"><see cref="Platform"/> Id to check the <see cref="Platform"/> for.</param>
        /// <returns>Boolean value indicating whether a <see cref="Platform"/> exists.</returns>
        private bool PlatformExists(int platformId)
        {
            try
            {
                var platform = GetRepository<Platform>().Get(platformId);
                return platform != null;
            }
            catch (EntityNotFoundException)
            {
                return false;
            }
        }

        /// <summary>
        /// Create a new <see cref="PlatformDetailsViewModel"/> for use in the Details View.
        /// </summary>
        /// <param name="platformID">Id of the <see cref="Platform"/> to retrieve.</param>
        /// <returns>new <see cref="PlatformDetailsViewModel"/>.</returns>
        private PlatformDetailsViewModel GetDetailsViewModel(int platformID)
        {
            var platform = GetRepository<Platform>().Get(platformID);

            var model = new PlatformDetailsViewModel()
            {
                Id = platform.Id,
                Name = platform.Name,
                NationId = platform.Owner.Id,
                Nation = GetNationName(platform),
                Version = platform.Version,
                Service = platform.Service.Name,
                ServiceId = platform.ServiceId,
                RoleId = platform.Role == null ? 0 : platform.Role.Id,
                RoleName = platform.Role == null ? string.Empty : platform.Role.Name,
                DataLinks = CreateDataLinkModels(platform.DataLinks),
                Comment = platform.Comment,
                RetirementYear = (platform.RetirementDate == null) ? default(int) : platform.RetirementDate.Value.Year,
                SourceReleaseDate = platform.SourceReleaseDate.Year
            };

            model = AppendModelLists(model);

            return model;
        }

        /// <summary>
        /// Create a list of <see cref="DataLinkViewModel"/>s.
        /// </summary>
        /// <param name="dataLinkImplementations"><see cref="DataLink"/> to implement into models.</param>
        /// <returns>A list of <see cref="DataLinkViewModel"/>s.</returns>
        private List<DataLinkViewModel> CreateDataLinkModels(
            ICollection<DataLinkImplementationDetail> dataLinkImplementations)
        {
            var dataLinks = GetRepository<DataLink>().Get();
            var priorities = GetRepository<DataLinkImplementationPriority>().Get();
            List<DataLinkViewModel> dataLinkModels = new List<DataLinkViewModel>();
            foreach (var implementation in dataLinkImplementations)
            {
                dataLinkModels.Add(
                    new DataLinkViewModel()
                    {
                        DataLinkId = implementation.DataLinkId,
                        PlatformId = dataLinkImplementations.First().PlatformId,
                        DataLinkName = implementation.DataLink.Name,
                        ImplementationDetail = new DataLinkImplementationViewModel()
                        {
                            Priority = implementation.DataLinkImplementationPriority.Name,
                            EndDate = implementation.EndDate.Year,
                            StartDate = implementation.StartDate.Year,
                            PlatformId = implementation.PlatformId,
                            DataLinkId = implementation.DataLinkId,
                            PriorityId = implementation.PriorityId,
                            Priorities = new SelectList(priorities, "Id", "Name"),
                            Reference = Guid.NewGuid(),
                            Id = implementation.Id
                        }
                    });
            }

            return dataLinkModels;
        }

        /// <summary>
        /// filter the <see cref="Platform"/>s by filter parameters provided by the ViewModel.
        /// </summary>
        /// <param name="model">The model to build a search criteria with.</param>
        /// <returns>An <see cref="IEnumerable{Platform}"/>.</returns>
        private IEnumerable<Platform> PlatformsMatchingSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteria = BuildSearchCriteria(model);

            IEnumerable<Platform> platforms = default(IEnumerable<Platform>);

            if (searchCriteria == default(Specification<Platform>))
            {
                platforms = GetRepository<Platform>().Get();
            }
            else
            {
                platforms = GetRepository<Platform>().Get(searchCriteria.Predicate);
            }

            return platforms;
        }

        /// <summary>
        /// Add nation parameters within the search query. If the user has selected 'NATO', allow multiple ids of the NATO <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="nationId">Id of the nation that has been selected as a search criteria.</param>
        /// <param name="builder">The builder being used to construct the query.</param>
        private void AddNationCriteria(int nationId, SpecificationBuilder<Platform> builder)
        {
            if (nationId == 0)
            {
                // If the user has selected NATO.
                var repo = GetRepository<DocumentOwner>();
                var dataLinkSupportStaff = repo.GetDataLinkSupportStaffOwner();
                var actOwner = repo.GetACTStaffOwner();
                var acoOwner = repo.GetACOStaffOwner();
                builder.AddAnd(
                    m => m.Owner.Id == dataLinkSupportStaff.Id ||
                         m.Owner.Id == acoOwner.Id ||
                         m.Owner.Id == actOwner.Id);
            }
            else
            {
                builder.AddAnd(p => p.Owner.Id == nationId);
            }
        }

        private Specification<Platform> BuildSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteriaBuilder = new SpecificationBuilder<Platform>();
            if (model.NationId != null)
            {
                AddNationCriteria(model.NationId.Value, searchCriteriaBuilder);
            }

            if (model.SearchText != null)
            {
                // TODO determine why the embedded specification predicates do not work with EF.
                var searchTextLowered = model.SearchText.ToLower();

                searchCriteriaBuilder.AddAnd(
                    p =>
                        p.Role.Name.ToLower().Contains(searchTextLowered) ||
                        p.Version.ToLower().Contains(searchTextLowered) ||
                        p.Name.ToLower().Contains(searchTextLowered) ||
                        p.Comment.ToLower().Contains(searchTextLowered));
            }

            if (model.DataLinkServiceFrom != null)
            {
                var dataLinkServiceFrom = new DateTime(model.DataLinkServiceFrom.Value, 1, 1);

                // TODO Research need for this embedded IF.  Currently required as otherwise search returns platforms because other Data Links they implement.
                if (model.DataLinkId == null)
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.StartDate >= dataLinkServiceFrom) > 0);
                }
                else
                {
                    searchCriteriaBuilder.AddAnd(
                        p =>
                            p.DataLinks.Count(
                                implementation =>
                                    implementation.StartDate >= dataLinkServiceFrom &&
                                    implementation.DataLink.Id == model.DataLinkId) > 0);
                }
            }

            if (model.DataLinkServiceTo != null)
            {
                var dataLinkServiceTo = new DateTime(model.DataLinkServiceTo.Value, 1, 1);

                // TODO Research need for this embedded IF. Currently required as otherwise search returns platforms because other Data Links they implement.
                if (model.DataLinkId == null)
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.EndDate <= dataLinkServiceTo) > 0);
                }
                else
                {
                    searchCriteriaBuilder.AddAnd(
                        p =>
                            p.DataLinks.Count(
                                implementation =>
                                    implementation.EndDate <= dataLinkServiceTo &&
                                    implementation.DataLink.Id == model.DataLinkId) > 0);
                }
            }

            if (model.SourceReleaseFrom != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.SourceReleaseDate >= model.SourceReleaseFrom);
            }

            if (model.SourceReleaseTo != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.SourceReleaseDate <= model.SourceReleaseTo);
            }

            if (model.DataLinkId != null)
            {
                searchCriteriaBuilder.AddAnd(
                    p => p.DataLinks.Count(implementation => implementation.DataLink.Id == model.DataLinkId) > 0);
            }

            return searchCriteriaBuilder.ToSpecification();
        }

        /// <summary>
        /// Adds the data required for the <see cref="SelectList"/>s of the search bar to its view model.
        /// </summary>
        /// <param name="searchModel">Model to populate.</param>
        private void AddSelectListDataToSearchModel(SearchBarViewModel searchModel)
        {
            var nations = GetRepository<Nation>().Get();
            var selectListItems = new List<SelectListItem>();
            foreach (var nation in nations)
            {
                selectListItems.Add(new SelectListItem() { Text = nation.Name, Value = nation.Id.ToString() });
            }

            var selectListItem = new SelectListItem() { Value = "0", Text = "NATO" };
            selectListItems.Add(selectListItem);
            searchModel.Nations = new SelectList(selectListItems.OrderBy(n => n.Text), "Value", "Text");

            var datalinks = GetRepository<DataLink>().Get().OrderBy(dl => dl.Name);
            searchModel.DataLinks = new SelectList(datalinks, "Id", "Name");
        }

        private Platform ConvertToDomainModel(PlatformDetailsViewModel model)
        {
            var role = GetRepository<PlatformRole>().Get(model.RoleId);
            var documentOwner = GetRepository<DocumentOwner>().Get(model.NationId);
            var service = GetRepository<Service>().Get(model.ServiceId);
            var domainModel = default(Platform);
            if (model.Id == 0)
            {
                domainModel = new Platform(model.Name, documentOwner, service, model.Id);
            }
            else
            {
                domainModel = GetRepository<Platform>().Get(model.Id);
            }

            domainModel.Comment = model.Comment;
            domainModel.Name = model.Name;
            domainModel.Role = role;
            domainModel.Service = service;

            domainModel.Owner = documentOwner;
            domainModel.Version = model.Version;
            domainModel.RetirementDate = new DateTime(model.RetirementYear, 1, 1);
            domainModel.SourceReleaseDate = new DateTime(model.SourceReleaseDate, 1, 1);

            foreach (var link in model.DataLinks)
            {
                var dataLinkDomainModel = ConvertDataLinkImplementationToDomain(link.ImplementationDetail, domainModel);
                domainModel.DataLinks.Add(dataLinkDomainModel);
            }

            return domainModel;
        }

        /// <summary>
        /// Convert a domain <see cref="DataLink"/> to a <see cref="DataLinkViewModel"/>.
        /// </summary>
        /// <param name="dataLink"><see cref="DataLink"/> to convert to a <see cref="DataLinkViewModel"/>.</param>
        /// <returns><see cref="DataLinkViewModel"/>.</returns>
        private DataLinkViewModel ConvertDataLinkToViewModel(DataLink dataLink)
        {
            var dataImplementationRepo = GetRepository<DataLinkImplementationDetail>();
            var priorityRepo = GetRepository<DataLinkImplementationPriority>();
            var priorities = priorityRepo.Get();
            var viewModel = new DataLinkViewModel()
            {
                DataLinkId = dataLink.Id,
                DataLinkName = dataLink.Name,
            };
            return viewModel;
        }

        private DataLinkImplementationViewModel NewDataLinkImplementationViewModel(
            int platformId,
            int startDate,
            int endDate,
            DataLinkImplementationPriority priority)
        {
            var model = new DataLinkImplementationViewModel()
            {
                PlatformId = platformId,
                StartDate = startDate,
                EndDate = endDate,
                Id = 0,
                Reference = Guid.NewGuid(),
                PriorityId = priority.Id,
                Priority = priority.Name
            };

            return model;
        }

        /// <summary>
        /// Converts the <see cref="DataLinkImplementationViewModel"/> to a <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <param name="model"><see cref="DataLinkImplementationViewModel"/> to convert to a <see cref="DataLinkImplementationDetail"/>.</param>
        /// <param name="platform"><see cref="Platform"/> that the <see cref="DataLinkImplementationDetail"/> will be for.</param>
        /// <returns><see cref="DataLinkImplementationDetail"/>.</returns>
        private DataLinkImplementationDetail ConvertDataLinkImplementationToDomain(
            DataLinkImplementationViewModel model,
            Platform platform)
        {
            var dataLink = GetRepository<DataLink>().Get(model.DataLinkId);
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityId);
            var domainModel = new DataLinkImplementationDetail(platform, dataLink, priority, model.Id)
            {
                EndDate = new DateTime(model.EndDate, 1, 1),
                StartDate = new DateTime(model.StartDate, 1, 1)
            };

            return domainModel;
        }

        /// <summary>
        /// Create a new <see cref="PlatformDetailsViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="PlatformDetailsViewModel"/>, with corresponding <see cref="SelectList"/>s.</returns>
        private PlatformDetailsViewModel NewPlatformDetailsViewModel()
        {
            var platformViewModel = new PlatformDetailsViewModel();
            platformViewModel = AppendModelLists(platformViewModel);
            return platformViewModel;
        }
    }
}
