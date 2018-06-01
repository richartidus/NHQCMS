using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.NTDLIP.Models.Builders;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller for the management of <see cref="DataLink"/> implementations.
    /// </summary>
    public class DataLinkImplementationController : CmsController
    {
        /// <summary>
        /// Set the file path for `_AddDataLinkImplementationModal`.
        /// </summary>
        private const string _pathToAddModal = "../../NTDLIP/Views/DataLink/_AddDataLinkImplementationModal";

        /// <summary>
        /// Set the file path for `_EditDataLinkImplementationModal`.
        /// </summary>
        private const string _pathToEditModal = "../../NTDLIP/Views/DataLink/_EditDataLinkImplementationModal";

        /// <summary>
        /// Set the file path for `_ModifyableDataLinkImplementationListModal`.
        /// </summary>
        private const string _pathToModifyableListModal = "../../NTDLIP/Views/DataLink/_ModifyableDataLinkImplementationsListModal";

        /// <summary>
        /// Set the file path for `_NoModifyableDataLinkImplementationModal`.
        /// </summary>
        private const string _pathToNoDataLinkModal = "../../NTDLIP/Views/DataLink/_NoModifyableDataLinkImplementationModal";

        /// <summary>
        /// Set the file path for `_DataLinkImplementationListModal`.
        /// </summary>
        private const string _pathToReadOnlyListModal = "../../NTDLIP/Views/DataLink/_DataLinkImplementationsListModal";

        /// <summary>
        /// Service for working with <see cref="DataLink"/> entities.
        /// </summary>
        private readonly IDataLinkService _dataLinkService;

        /// <summary>
        /// Service for working with <see cref="DataLinkImplementationDetail"/> entities.
        /// </summary>
        private readonly IDataLinkImplementationService _dataLinkImplementationService;

        /// <summary>
        /// Service for working with <see cref="DataLinkImplementationPriority"/> entities.
        /// </summary>
        private readonly IPriorityService _priorityService;

        /// <summary>
        /// Service for working with <see cref="Platform"/> entities.
        /// </summary>
        private readonly IPlatformService _platformService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationController"/> class.
        /// </summary>
        /// <param name="logger">The <see cref="ILogger"/> for the <see cref="DataLinkImplementationController"/>.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> for the <see cref="DataLinkImplementationController"/>.</param>
        /// <param name="dataLinkService">The service for interacting with <see cref="DataLink"/> entitites.</param>
        /// <param name="priorityService">The service for interacting with <see cref="DataLinkImplementationPriority"/> entities.</param>
        /// <param name="platformService">The service for interacting with <see cref="Platform"/> entities.</param>
        /// <param name="dataLinkImplementationService">The service for interacting with <see cref="DataLinkImplementationDetail"/> entities.</param>
        public DataLinkImplementationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDataLinkService dataLinkService,
            IPriorityService priorityService,
            IPlatformService platformService,
            IDataLinkImplementationService dataLinkImplementationService)
            : base(logger, unitOfWork)
        {
            _dataLinkService = dataLinkService
                ?? throw new ArgumentNullException(nameof(dataLinkService));
            _platformService = platformService
                ?? throw new ArgumentNullException(nameof(platformService));
            _priorityService = priorityService
                ?? throw new ArgumentNullException(nameof(priorityService));
            _dataLinkImplementationService = dataLinkImplementationService
               ?? throw new ArgumentNullException(nameof(dataLinkImplementationService));
        }

        /// <summary>
        /// Gets the modal contents for updating the <see cref="DataLinkImplementationDetail"/>s of a <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The <see cref="Platform"/> Id.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult ModifyableDataLinkImplementationsListModal(int platformId)
        {
            var returnResult = default(ActionResult);
            Response.StatusCode = 500;
            try
            {
                var viewModel = _platformService.Get(platformId).DataLinks.Select(datalink => new DataLinkImplementationListItemViewModel
                {
                    Id = datalink.Id,
                    PlatformId = platformId,
                    Name = datalink.DataLink.Name,
                    StartYear = datalink.StartDate.Year,
                    EndYear = datalink.EndDate.Year,
                    Priority = datalink.DataLinkImplementationPriority.Name
                });
                if (viewModel.Any())
                {
                    returnResult = PartialView(_pathToModifyableListModal, viewModel);
                    Response.StatusCode = 200;
                }
                else
                {
                    ProvideFeedback(
                        MessageType.Info,
                        "This platform does not have any data link implementations, Click the 'Add Data Link' button below to add one.",
                        200);
                    var model = new DataLinkImplementationListItemViewModel
                    {
                        PlatformId = platformId
                    };
                    returnResult = PartialView(_pathToNoDataLinkModal, model);
                }
            }
            catch (EntityNotFoundException ex)
            {
                throw new EntityNotFoundException($"{nameof(Platform)} could not be found." + ex.Message);
            }

            return returnResult;
        }

        /// <summary>
        /// A method that returns the <see cref="PartialViewResult"/> for the `_EditDataLinkImplementation.cshtml` modal.
        /// </summary>
        /// <param name="dataLinkImplementationId">The Id of the <see cref="DataLinkImplementationDetail"/> to create a <see cref="DataLinkImplementationListItemViewModel"/> with.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult UpdateDataLinkImplementationModal(int dataLinkImplementationId)
        {
            var dataLinkImplementationDetail = _dataLinkImplementationService.Get(dataLinkImplementationId);
            var platform = dataLinkImplementationDetail.Platform;
            var viewModel = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService)
                        .SetSelectListSelectedValue(dataLinkImplementationDetail.DataLink.Id, dataLinkImplementationDetail.PriorityId)
                        .SetDomainModel(dataLinkImplementationDetail)
                        .SetPlatform(platform)
                        .Build();

            return PartialView(_pathToEditModal, viewModel);
        }

        /// <summary>
        /// A method that updates a pre-existing <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <param name="model">The model containing the data needed to post to the database.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult UpdateDataLinkImplementationModal(DataLinkImplementationListItemViewModel model)
        {
            var returnResult = PartialView(_pathToEditModal, model);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var domainModel = new DataLinkImplementationDomainModelBuilder(UnitOfWork, _dataLinkService, _platformService, _priorityService)
                    .SetViewModel(model)
                    .Build();
                _dataLinkImplementationService.Save(domainModel);
                ProvideFeedback(
                    MessageType.Success,
                    "Successfully updated data link implementation.",
                    200);
                returnResult = default(PartialViewResult);
            }
            else
            {
                var viewModel = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService)
                    .SetDomainModel(_dataLinkImplementationService.Get(model.Id.Value))
                    .Build();
                returnResult = PartialView(_pathToEditModal, viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// A method that returns the <see cref="PartialViewResult"/> for the `_EditDataLinkImplementation.cshtml` modal.
        /// </summary>
        /// <param name="platformId">The Id of the <see cref="Platform"/> associated to the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult AddDataLinkImplementationModal(int platformId)
        {
            var viewModel = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService)
                        .SetPlatform(_platformService.Get(platformId))
                        .Build();

            return PartialView(_pathToAddModal, viewModel);
        }

        /// <summary>
        /// Posts the new <see cref="DataLinkImplementationDetail"/> to the server.
        /// </summary>
        /// <param name="model">The view model to convert to a <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>Either a <see cref="ActionResult"/> or a <see cref="PartialViewResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AddDataLinkImplementationModal(DataLinkImplementationListItemViewModel model)
        {
            var returnResult = default(ActionResult);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var domainModelBuilder = new DataLinkImplementationDomainModelBuilder(UnitOfWork, _dataLinkService, _platformService, _priorityService);
                var domainModel = domainModelBuilder
                    .SetViewModel(model)
                    .Build();
                _dataLinkImplementationService.Save(domainModel);
                ProvideFeedback(
                    MessageType.Success,
                    "Successfully added new data link implementation.",
                    200);
            }
            else
            {
                var viewModelBuilder = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService);
                var viewModel = viewModelBuilder
                    .SetPlatform(_platformService.Get(model.PlatformId.Value))
                    .Build();

                returnResult = PartialView(_pathToAddModal, viewModel);
            }

            return returnResult;
        }

        /// <summary>
        /// Gets the modal contents for viewing a <see cref="Platform"/>s <see cref="DataLinkImplementationDetail"/>s.
        /// </summary>
        /// <param name="platformId">The Id of the <see cref="Platform"/> to view the <see cref="DataLinkImplementationDetail"/>s for.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipViewExport)]
        public PartialViewResult DataLinkImplementationsListModal(int platformId)
        {
            var viewModel = _platformService.Get(platformId).DataLinks.Select(datalink => new DataLinkListItemViewModel
            {
                Id = datalink.Id,
                Name = datalink.DataLink.Name,
                StartYear = datalink.StartDate.Year,
                EndYear = datalink.EndDate.Year,
                Priority = datalink.DataLinkImplementationPriority.Name
            });

            return PartialView(_pathToReadOnlyListModal, viewModel);
        }

        /// <summary>
        /// A method that deletes a <see cref="DataLinkImplementationDetail"/> to the database and returns the `_ModifyableDataLinkImplementationsListModal.cshtml`.
        /// </summary>
        /// <param name="dataLinkImplementationId">The Id of the <see cref="DataLinkImplementationDetail"/> to delete.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteDataLinkImplementation(int dataLinkImplementationId)
        {
            var returnResult = default(ActionResult);
            Response.StatusCode = 400;
            try
            {
                var dataLinkImplementation = _dataLinkImplementationService.Get(dataLinkImplementationId);
                _dataLinkImplementationService.Delete(dataLinkImplementation);

                var viewModel = _platformService.Get(dataLinkImplementation.PlatformId).DataLinks.Select(datalink => new DataLinkImplementationListItemViewModel
                {
                    Id = datalink.Id,
                    PlatformId = dataLinkImplementation.PlatformId,
                    Name = datalink.DataLink.Name,
                    StartYear = datalink.StartDate.Year,
                    EndYear = datalink.EndDate.Year,
                    Priority = datalink.DataLinkImplementationPriority.Name
                });
                if (viewModel.Any())
                {
                    ProvideFeedback(
                        MessageType.Success,
                        "Successfully deleted data link implementation.",
                        200);
                    returnResult = ModifyableDataLinkImplementationsListModal(dataLinkImplementation.PlatformId);
                }
                else
                {
                    ProvideFeedback(
                        MessageType.Success,
                        "Successfully deleted data link implementation. There are no data link implementations to view, Please click 'Add Data Link' to add one.",
                        200);
                    var model = new DataLinkImplementationListItemViewModel
                    {
                        PlatformId = dataLinkImplementation.PlatformId
                    };
                    returnResult = PartialView(_pathToNoDataLinkModal, model);
                }
            }
            catch (EntityNotFoundException ex)
            {
                ProvideFeedback(
                    MessageType.Error,
                    "Unable to delete data link implementation, please contact your administrator.",
                    500);
            }

            return returnResult;
        }

        /// <summary>
        /// Gets the modal contents for updating the <see cref="DataLinkImplementationDetail"/>s of a <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The <see cref="Platform"/> Id.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult NoModifyableDataLinkImplementationModal(int platformId)
        {
            var model = new DataLinkImplementationListItemViewModel
            {
                PlatformId = platformId
            };

            return PartialView(_pathToNoDataLinkModal, model);
        }

        /// <summary>
        /// Provides feedback to the user based on parameters.
        /// </summary>
        /// <param name="messageType">The type of message that wil be displayed.</param>
        /// <param name="message">The message body.</param>
        /// <param name="responseCode">The optional response code to include in the user feedback.</param>
        public void ProvideFeedback(MessageType messageType, string message, int? responseCode)
        {
            if (responseCode != null)
            {
                Response.StatusCode = responseCode.Value;
            }

            TempData["Message"] = new ProcessViewModelMessage(
                    messageType,
                    message);
        }
    }
}
