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
        /// <param name="groupId">Id of the group.</param>
        /// <returns>Action result appropriate for the carried out action.</returns>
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
        /// <returns>The modal contents.</returns>
        public PartialViewResult UpdatePlatformModal(int id)
        {
            var viewModel = new UpdatePlatformModalViewModelBuilder(_serviceService, _platformRoleService)
                .SetPlatform(_platformService.Get(id))
                .Build();

            return PartialView("../../NTDLIP/Views/Shared/_UpdatePlatformModal", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <returns>The modal contents.</returns>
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

            return PartialView("../../NTDLIP/Views/Platform/_ViewDataLinksModal", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <returns>The modal contents.</returns>
        public PartialViewResult EditDataLinksModal(int id)
        {
            var viewModel = _platformService.Get(id).DataLinks.Select(datalink => new UpdateDataLinkListItemViewModel
            {
                Id = datalink.Id,
                Name = datalink.DataLink.Name,
                StartYear = datalink.StartDate.Year,
                EndYear = datalink.EndDate.Year,
                Priority = datalink.DataLinkImplementationPriority.Name
            });

            return PartialView("../../NTDLIP/Views/Platform/_EditDataLinksModal", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The id of the <see cref="Platform"/> to update.</param>
        /// <returns>The modal contents.</returns>
        public PartialViewResult PlatformDetailsView(int id)
        {
            var viewModel = new UpdatePlatformModalViewModelBuilder(_serviceService, _platformRoleService)
                .SetPlatform(_platformService.Get(id))
                .Build();

            return PartialView("../../NTDLIP/Views/Shared/_PlatformDetailsView", viewModel);
        }

        /// <summary>
        /// Post the details of the platform.
        /// </summary>
        /// <param name="model">Platform model.</param>
        /// <returns>Model with data.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PlatformDetailsViewModel model)
        {
            try
            {
                RemoveDataLinkEntryValidation();
                if (ModelState.IsValid)
                {
                    UpdatePlatform(model);
                    model.Message = new ProcessViewModelMessage(
                        MessageType.Success,
                        "Platform and Data Link Implementations saved successfully.");
                    ModelState.Clear();
                }
            }
            catch (Exception ex)
            {
                var errorReference = Logger.LogUnhandledException(ex);
                model.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    $"Platform could not be saved. Please contact your system administrator. Error reference: - {errorReference}");
            }

            var viewModel = AppendModelLists(model);
            TempData["Message"] = viewModel.Message;

            return PartialView("../../NTDLIP/Views/Shared/_PlatformEditModal", viewModel);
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
                if (UserIsOfPlatformNation(model.ID))
                {
                    platformRepo.Delete(model.ID);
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
        /// Return a view for adding a data link to the Platform model.
        /// </summary>
        /// <param name="model">Model to add the data link to.</param>
        /// <returns>View for the new data link.</returns>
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
        /// Delete a data link implementation.
        /// </summary>
        /// <param name="model">Model containing the data link implementation id.</param>
        /// <param name="dataLinkToRemove">Data link to delete.</param>
        /// <returns>View of Platform Details.</returns>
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
                if (model.ID != 0)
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
        /// Return the view for creating a new platform.
        /// </summary>
        /// <returns>View for creating a new platform.</returns>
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

            viewModel.NationID = nation.Id;
            viewModel.DataLinks = new List<DataLinkViewModel>();
            return View("../../NTDLIP/Views/Platform/Add", viewModel);
        }

        /// <summary>
        /// Save the model when creating a new platform.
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
        /// Save the details of a link within the view model.
        /// </summary>
        /// <param name="model">Model to save the details of.</param>
        /// <param name="dataLinkRef">A guid of a data link.</param>
        /// <returns>Partial view result containing new model data.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SaveLink(PlatformDetailsViewModel model, string linkId)
        {
            try
            {
                var link =
                    model.DataLinks.FirstOrDefault(m => m.ImplementationDetail.Reference.ToString() == linkId);
                var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityId);
                if (link != null)
                {
                    RemoveMainViewEntryValidation();
                    if (ModelState.IsValid)
                    {
                        model.DataLinks.Find(m => m == link).ImplementationDetail.StartDate = model.StartYear;
                        model.DataLinks.Find(m => m == link).ImplementationDetail.EndDate = model.EndYear;
                        model.DataLinks.Find(m => m == link).ImplementationDetail.PriorityID = model.PriorityId;
                        model.DataLinks.Find(m => m == link).ImplementationDetail.Priority = priority.Name;
                        model.Message = new ProcessViewModelMessage(
                            MessageType.Success,
                            "Saved Data Link Implementation. Please save the platform to confirm these changes.");
                        ModelState.Clear();
                    }
                }
                else
                {
                    model.Message = new ProcessViewModelMessage(
                        MessageType.Error,
                        "Error saving Data Link Implementation - Data Link Reference does not exist.");
                }
            }
            catch (Exception ex)
            {
                var errorReference = Logger.LogUnhandledException(ex);
                model.Message = new ProcessViewModelMessage(
                    MessageType.Error,
                    $"Error saving Data Link Implementation. Please contact your system administrator. Error Reference - {errorReference}");
            }

            var viewModel = AppendModelLists(model);
            TempData["Message"] = viewModel.Message;
            return PartialView("~/NTDLIP/Views/Platform/_EditDataLinks.cshtml", viewModel);
        }

        /// <summary>
        /// This is a function to determine whether the user is able to modify the <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The ID needed to determine whether the user is able to modify the <see cref="Platform"/>.</param>
        /// <returns>An integer, 1 = read, 2 = write.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        public int DetermineReadWriteStatus(int platformId)
        {
            int status = 0;
            if (PlatformExists(platformId))
            {
                PlatformDetailsViewModel model = GetDetailsViewModel(platformId);

                if (UserIsOfPlatformNation(model.ID) &&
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
        /// Returns the view for platform details.
        /// </summary>
        /// <param name="platformId">Platform ID to retrieve platform.</param>
        /// <returns>Partial View or HTTP Not Found.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar]
        public ActionResult ViewDetails(int platformId)
        {
            ActionResult result;
            if (PlatformExists(platformId))
            {
                PlatformDetailsViewModel model = GetDetailsViewModel(platformId);

                if (UserIsOfPlatformNation(model.ID) &&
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
        /// Return JSON object of a Data Link object.
        /// </summary>
        /// <param name="model">View model, provided by the view.</param>
        /// <param name="dataLinkRef">Guid refence of the object to get model data for.</param>
        /// <returns>JSON object containing the Data Link object.</returns>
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
                    ID = dataLink.DataLinkID,
                    Name = dataLink.DataLinkName,
                    Priority = dataLink.ImplementationDetail.PriorityID,
                    StartYear = dataLink.ImplementationDetail.StartDate.ToString(),
                    EndYear = dataLink.ImplementationDetail.EndDate.ToString(),
                },
                JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Return JSON object of a Data Link object. Used to Read only view - Needs to be refactored but has been left due to lack of time.
        /// </summary>
        /// <param name="platformId">Platform to link Data Link object to.</param>
        /// <param name="dataLinkId">Data Link object to find.</param>
        /// <returns>JSON object containing the Data Link object.</returns>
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
        /// Return a boolean value as to whether a Document owner is NATO.
        /// </summary>
        /// <param name="platform">Document Owner to determine whether is NATO.</param>
        /// <returns>boolean value as to whether a Document Owner is NATO.</returns>
        public bool DocumentOwnerIsNtdlipNATO(DocumentOwner documentOwner)
        {
            var user = GetCurrentUser();
            var natoDocumentOwners = GetRepository<DocumentOwner>().GetNTDLIPNatoDocumentOwners();
            return natoDocumentOwners.Any(m => m.Id == documentOwner.Id);
        }

        /// <summary>
        /// Converts list of platform domain models into view models for the index view.
        /// </summary>
        /// <param name="platforms"></param>
        /// <returns></returns>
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
        /// Update a platform within the database, providing an existing platform details view model
        /// </summary>
        /// <param name="model">View model to update the platform within the database with</param>
        private void UpdatePlatform(PlatformDetailsViewModel model)
        {
            var repo = GetRepository<Platform>();
            using (var transaction = repo.BeginTransaction())
            {
                try
                {
                    UpdateExistingDataLinkImplementations(model);
                    CreateNewDataLinkImplementations(model);
                    UpdateAndSavePlatform(model);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Update and save the platform, derived from a view model
        /// </summary>
        /// <param name="model">View model to save the platform from</param>
        private void UpdateAndSavePlatform(PlatformDetailsViewModel model)
        {
            var platform = GetRepository<Platform>().Get(model.ID);
            platform.Comment = model.Comment;
            platform.Name = model.Name;
            platform.PlatformRoleId = model.RoleID;
            platform.ServiceId = model.ServiceID;
            platform.OwnerId = model.NationID;
            platform.SourceReleaseDate = new DateTime(model.SourceReleaseDate, 1, 1);
            platform.RetirementDate = new DateTime(model.RetirementYear, 1, 1);
            platform.Version = model.Version;
            GetRepository<Platform>().Save(platform);
        }

        /// <summary>
        /// Create new data link implementations, where they are not already existing in the database
        /// </summary>
        /// <param name="model">Model to create new data link implementations from</param>
        private void CreateNewDataLinkImplementations(PlatformDetailsViewModel model)
        {
            var existingDataLinks = GetRepository<DataLinkImplementationDetail>().Get(m => m.PlatformId == model.ID);
            if (model.DataLinks != null)
            {
                foreach (var dataLinkViewModel in model.DataLinks)
                {
                    if (existingDataLinks.Where(dl => dl.Id == dataLinkViewModel.ImplementationDetail.Id).Count() == 0)
                    {
                        dataLinkViewModel.ImplementationDetail.PlatformID = model.ID;
                        SaveNewDataLinkImplementation(dataLinkViewModel.ImplementationDetail);
                    }
                }
            }
        }

        /// <summary>
        /// Create and save a new data link implementation, constructed from a data link implementation view model
        /// </summary>
        /// <param name="model">model to </param>
        private void SaveNewDataLinkImplementation(DataLinkImplementationViewModel model)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            var platform = GetRepository<Platform>().Get(model.PlatformID);
            var dataLink = GetRepository<DataLink>().Get(model.DataLinkID);
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityID);
            var newDataLinkImplementation = new DataLinkImplementationDetail(platform, dataLink, priority)
            {
                StartDate = new DateTime(model.StartDate, 1, 1),
                EndDate = new DateTime(model.EndDate, 1, 1)
            };
            repo.Save(newDataLinkImplementation);
        }

        /// <summary>
        /// Update the existing data link implementations, deleting or updating them as required.
        /// </summary>
        /// <param name="model">Model to update data link implementations for</param>
        private void UpdateExistingDataLinkImplementations(PlatformDetailsViewModel model)
        {
            var dataLinkImplementationsForPlatform =
                GetRepository<DataLinkImplementationDetail>().Get(m => m.PlatformId == model.ID);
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
        /// Deletes a data link implementation within the database
        /// </summary>
        /// <param name="detail">Data link Implementation to delete</param>
        private void DeleteDataLinkImplementation(DataLinkImplementationDetail detail)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            repo.Delete(detail.Id);
        }

        /// <summary>
        /// Updates a data link implementation within the database, via the view model that is provided
        /// </summary>
        /// <param name="detail">Data link implementation to update within the database</param>
        /// <param name="viewModel">View Model to update data link implementation for</param>
        private void UpdateDataLinkImplementation(
            DataLinkImplementationDetail detail,
            DataLinkImplementationViewModel viewModel)
        {
            var repo = GetRepository<DataLinkImplementationDetail>();
            detail.PriorityId = viewModel.PriorityID;
            detail.StartDate = new DateTime(viewModel.StartDate, 1, 1);
            detail.EndDate = new DateTime(viewModel.EndDate, 1, 1);
            repo.Save(detail);
        }

        /// <summary>
        /// Remove date validation, due to unwanted ids being placed within view
        /// </summary>
        /// <param name="Data Links">Data links to remove date validation for</param>
        private void RemoveDataLinkEntryValidation()
        {
            ModelState.Remove("AvailableDataLinkID");
            ModelState.Remove("PriorityID");
            ModelState.Remove("StartYear");
            ModelState.Remove("EndYear");
        }

        /// <summary>
        /// Remove main view entry validation, to be used for submitting/editing a data link implementation
        /// </summary>
        private void RemoveMainViewEntryValidation()
        {
            ModelState.Remove("Name");
            ModelState.Remove("RoleID");
            ModelState.Remove("SourceReleaseDate");
            ModelState.Remove("RetirementYear");
        }

        /// <summary>
        /// Add a list of errors to the model state
        /// </summary>
        /// <param name="errors">Errors to add to the model state</param>
        /// <param name="key">Key of the model property</param>
        private void AddModelErrors(ModelErrorCollection errors, string key)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(key, error.ErrorMessage);
            }
        }

        /// <summary>
        /// return the correct partial view for creation or editin
        /// </summary>
        /// <param name="model">View model to determine the correct partial view from </param>
        /// <returns>Correct partial view result, depending on whether the platform is being edited or created.</returns>
        private PartialViewResult ReturnPartialForEditingOrCreation(PlatformDetailsViewModel model)
        {
            var partialView = default(PartialViewResult);
            if (model.ID == 0)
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
        /// Add a new data link implementation to an existing view model
        /// </summary>
        /// <param name="model">View model to add to</param>
        /// <param name="dataLinkViewModel">Data Link view model to add to the existing platform details view model</param>
        private void AddNewDataLinkToViewModel(PlatformDetailsViewModel model, DataLinkViewModel dataLinkViewModel)
        {
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityId);
            var implementation = NewDataLinkImplementationViewModel(0, model.StartYear, model.EndYear, priority);
            implementation.DataLinkID = model.AvailableDataLinkID;
            dataLinkViewModel.ImplementationDetail = implementation;
            if (model.DataLinks == null)
            {
                model.DataLinks = new List<DataLinkViewModel>();
            }

            model.DataLinks.Add(dataLinkViewModel);
        }

        /// <summary>
        /// Append Select Lists to the view model, for use in the view
        /// </summary>
        /// <param name="model">Model to append lists to</param>
        /// <returns>Model with select lists appended.</returns>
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
        /// Return a boolean value as to whether the System User is a Head of Delegate
        /// Of a nation responsible for a platform
        /// </summary>
        /// <param name="platformId">Platform Id, linking to a platform.</param>
        /// <returns>Boolean value as to whether the System User is a Head of Delegate for the provided platform</returns>
        private bool UserIsOfPlatformNation(int platformId)
        {
            var platformRepo = GetRepository<Platform>();
            var platform = platformRepo.Get(platformId);
            var platformNation = GetPlatformOwner(platform);

            return IsOfNationality(GetCurrentUser(), platformNation);
        }

        /// <summary>
        /// Return a boolean value as to whether the System user is of the same nationality as a Document Owner
        /// </summary>
        /// <param name="user">System user to check for nationality for</param>
        /// <param name="owner">Document Owner to check for nationality for</param>
        /// <returns>Boolean value as to whether the System user is of the same nationality as the provided Document Owner</returns>
        private bool IsOfNationality(User user, DocumentOwner owner)
        {
            var isOfNationality = false;
            isOfNationality = user.GetParticipatingEntity().Id == owner.Id;

            return isOfNationality;
        }

        /// <summary>
        /// Retrieve the nation to whom the platform belongs to
        /// </summary>
        /// <param name="platform">Platform to find owner for</param>
        /// <returns>Document Owner for the platform</returns>
        private DocumentOwner GetPlatformOwner(Platform platform)
        {
            var ownerId = platform.OwnerId;
            var documentOwnerRepo = GetRepository<DocumentOwner>();
            var documentOwner = documentOwnerRepo.Get(ownerId);
            return documentOwner;
        }

        /// <summary>
        /// Prepares the action result to be a view with the platforms returned by the search criteria
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private ActionResult ReturnSearchAction(SearchBarViewModel model)
        {
            MainViewModel mainModel = CreateMainViewModel(model);
            var platforms = PlatformsMatchingSearchCriteria(model);
            mainModel.TableModels = ConvertDomainModelsToIndexViewModels(platforms);

            return View("../../NTDLIP/Views/Platform/Index", mainModel);
        }

        /// <summary>
        /// Prepates the action result to be a csv with the platforms returned by the search criteria
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private ActionResult ReturnCsvExport(SearchBarViewModel model)
        {
            var platforms = PlatformsMatchingSearchCriteria(model);

            return GetCsvFileResultForPlatforms(platforms);
        }

        /// <summary>
        /// Prepares the controllers response for returning a csv file of the provided platforms
        /// </summary>
        /// <param name="platforms"></param>
        /// <returns></returns>
        private FileContentResult GetCsvFileResultForPlatforms(IEnumerable<Platform> platforms)
        {
            var filedata = GetPlatformCsvByteData(platforms);
            AppendContentDispositionToHttpResponse();
            const string contentType = "text/csv";
            return File(filedata, contentType);
        }

        /// <summary>
        /// Returns a CSV of provided platforms as byte data
        /// </summary>
        /// <param name="platforms"></param>
        /// <returns></returns>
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
        /// Writes the platforms to the provided stream
        /// </summary>
        /// <param name="platforms">Platforms to write to CSV</param>
        /// <param name="stream">Stream to write CSV to</param>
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
        /// Appends the content disposition of the CSV file to the http response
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
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
        private MainViewModel CreateMainViewModel()
        {
            return CreateMainViewModel(new SearchBarViewModel());
        }

        /// <summary>
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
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
        /// Return boolean value indicating whether a platform exists
        /// </summary>
        /// <param name="platformId">platform id to check the platform for</param>
        /// <returns>Boolean value indicating whether a platform exists</returns>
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
        /// Create a new Platform Details model for use in the Details View
        /// </summary>
        /// <param name="platformID">Id of the platform to retrieve</param>
        /// <returns>new PlatformDetails Model</returns>
        private PlatformDetailsViewModel GetDetailsViewModel(int platformID)
        {
            var platform = GetRepository<Platform>().Get(platformID);

            var model = new PlatformDetailsViewModel()
            {
                ID = platform.Id,
                Name = platform.Name,
                NationID = platform.Owner.Id,
                Nation = GetNationName(platform),
                Version = platform.Version,
                Service = platform.Service.Name,
                ServiceID = platform.ServiceId,
                RoleID = platform.Role == null ? 0 : platform.Role.Id,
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
        /// Create a list of DataLinkViewModels
        /// </summary>
        /// <param name="dataLinkImplementations">Data links to implement into models</param>
        /// <returns></returns>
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
                        DataLinkID = implementation.DataLinkId,
                        PlatformId = dataLinkImplementations.First().PlatformId,
                        DataLinkName = implementation.DataLink.Name,
                        ImplementationDetail = new DataLinkImplementationViewModel()
                        {
                            Priority = implementation.DataLinkImplementationPriority.Name,
                            EndDate = implementation.EndDate.Year,
                            StartDate = implementation.StartDate.Year,
                            PlatformID = implementation.PlatformId,
                            DataLinkID = implementation.DataLinkId,
                            PriorityID = implementation.PriorityId,
                            Priorities = new SelectList(priorities, "Id", "Name"),
                            Reference = Guid.NewGuid(),
                            Id = implementation.Id
                        }
                    });
            }

            return dataLinkModels;
        }

        /// <summary>
        /// filter the platforms by filter parameters provided by the ViewModel
        /// </summary>
        /// <param name="platforms"></param>
        /// <param name="model"></param>
        /// <returns></returns>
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
        /// Add nation parameters within the search query. If the user has selected 'NATO', allow multiple ids of the NATO document owners.
        /// </summary>
        /// <param name="nationId">Id of the nation that has been selected as a search criteria</param>
        /// <param name="builder">The builder being used to construct the query.</param>
        private void AddNationCriteria(int nationId, SpecificationBuilder<Platform> builder)
        {
            if (nationId == 0)
            {
                // If the user has selected NATO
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

                // TODO Research need for this embedded IF.  Currently required as otherwise search returns platforms because other Data Links they implement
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
        /// Adds the data required for the select lists of the search bar to its view model.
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
            var role = GetRepository<PlatformRole>().Get(model.RoleID);
            var documentOwner = GetRepository<DocumentOwner>().Get(model.NationID);
            var service = GetRepository<Service>().Get(model.ServiceID);
            var domainModel = default(Platform);
            if (model.ID == 0)
            {
                domainModel = new Platform(model.Name, documentOwner, service, model.ID);
            }
            else
            {
                domainModel = GetRepository<Platform>().Get(model.ID);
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
        /// Convert a domain data link to a view model.
        /// </summary>
        /// <param name="dataLink">Data link to convert to a view model.</param>
        /// <returns>View model data link.</returns>
        private DataLinkViewModel ConvertDataLinkToViewModel(DataLink dataLink)
        {
            var dataImplementationRepo = GetRepository<DataLinkImplementationDetail>();
            var priorityRepo = GetRepository<DataLinkImplementationPriority>();
            var priorities = priorityRepo.Get();
            var viewModel = new DataLinkViewModel()
            {
                DataLinkID = dataLink.Id,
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
                PlatformID = platformId,
                StartDate = startDate,
                EndDate = endDate,
                Id = 0,
                Reference = Guid.NewGuid(),
                PriorityID = priority.Id,
                Priority = priority.Name
            };

            return model;
        }

        /// <summary>
        /// Converts the data link implementation to a domain model.
        /// </summary>
        /// <param name="model">Data Link Implementation View Model to convert to a Domain model.</param>
        /// <parm name="platform">Platform that the implementation detail will be for.</parm>
        /// <returns>Domain model of the Data Link Implementation.</returns>
        private DataLinkImplementationDetail ConvertDataLinkImplementationToDomain(
            DataLinkImplementationViewModel model,
            Platform platform)
        {
            var dataLink = GetRepository<DataLink>().Get(model.DataLinkID);
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityID);
            var domainModel = new DataLinkImplementationDetail(platform, dataLink, priority, model.Id)
            {
                EndDate = new DateTime(model.EndDate, 1, 1),
                StartDate = new DateTime(model.StartDate, 1, 1)
            };

            return domainModel;
        }

        /// <summary>
        /// Create a new platform details view model.
        /// </summary>
        /// <returns>A new platform details view model, with corresponding select lists.</returns>
        private PlatformDetailsViewModel NewPlatformDetailsViewModel()
        {
            var platformViewModel = new PlatformDetailsViewModel();
            platformViewModel = AppendModelLists(platformViewModel);
            return platformViewModel;
        }
    }
}
