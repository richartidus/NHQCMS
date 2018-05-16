using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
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
        /// A method that builds and returns a <see cref="PartialViewResult"/> for modifying a <see cref="DataLink"/>.
        /// </summary>
        /// <param name="dataLinkImplementationId">The Id of the <see cref="DataLinkImplementationDetail"/> to modify.</param>
        /// <param name="platformId">The Id of the <see cref="Platform"/> to include in the model.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult EditDataLinkImplementationModal(int dataLinkImplementationId, int platformId)
        {
            var dataLinkImplementation = _dataLinkImplementationService.Get(dataLinkImplementationId);
            var platform = _platformService.Get(platformId);

            var viewModel = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService)
                            .SetDataLinkImplementation(dataLinkImplementation)
                            .SetPlatform(platform)
                            .Build();

            return PartialView("../../NTDLIP/Views/DataLink/_EditDataLinkImplementationModal", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for updating the <see cref="DataLinkImplementationDetail"/>s of a <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The <see cref="Platform"/> Id.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult ModifyableDataLinkImplementationsListModal(int platformId)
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

            return PartialView("../../NTDLIP/Views/DataLink/_ModifyableDataLinkImplementationsListModal", viewModel);
        }

        /// <summary>
        /// A method that builds and returns a <see cref="PartialViewResult"/> for adding a <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <param name="platformId">The Id of the <see cref="Platform"/> associated to the <see cref="DataLinkImplementationDetail"/>.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult AddDataLinkImplementationModal(int platformId)
        {
            var platform = _platformService.Get(platformId);
            var viewModel = new DataLinkImplementationViewModelBuilder(_dataLinkService, _priorityService)
                            .SetPlatform(platform)
                            .Build();

            return PartialView("../../NTDLIP/Views/DataLink/_AddDataLinkImplementationModal", viewModel);
        }

        /// <summary>
        /// A method that posts the new <see cref="DataLink"/> to the database and returns the `_ModifyableDataLinkImplementationsListModal.cshtml`.
        /// </summary>
        /// <param name="model">The model containing the data needed to post to the database.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult SaveLink(DataLinkImplementationListItemViewModel model)
        {
            var builder = new DataLinkImplementationDomainModelBuilder(UnitOfWork, _dataLinkService, _platformService, _priorityService);
            var domainModel = builder
                .SetViewModel(model)
                .Build();

            _dataLinkImplementationService.Save(domainModel);

            return default(ActionResult);
        }

        /// <summary>
        /// Gets the modal contents for updating a <see cref="Platform"/>.
        /// </summary>
        /// <param name="platformId">The Id of the <see cref="Platform"/> to view the <see cref="DataLinkImplementationDetail"/>s for.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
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

            return PartialView("../../NTDLIP/Views/DataLink/_DataLinkImplementationsListModal", viewModel);
        }

        /// <summary>
        /// A method that posts the new <see cref="DataLink"/> to the database and returns the `_ModifyableDataLinkImplementationsListModal.cshtml`.
        /// </summary>
        /// <param name="model">The model containing the data needed to post to the database.</param>
        /// <returns>An <see cref="ActionResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult EditLink(DataLinkImplementationListItemViewModel model)
        {
            var builder = new DataLinkImplementationDomainModelBuilder(UnitOfWork, _dataLinkService, _platformService, _priorityService);
            var domainModel = builder
                .SetViewModel(model)
                .Build();

            _dataLinkImplementationService.Save(domainModel);

            return default(ActionResult);
        }

        /// <summary>
        /// A method that posts the new <see cref="DataLink"/> to the database and returns the `_EditDataLinksModal.cshtml`.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DataLinkImplementationDetail"/> to delete.</param>
        /// <param name="platformId">The Id of the <see cref="Platform"/> to build a <see cref="UpdateDataLinkListItemViewModel"/> with.</param>
        /// <param name="response">A boolean to indicate whether a response is needed or not.</param>
        /// <param name="responseMessage">The response body.</param>
        /// <returns>A <see cref="PartialViewResult"/>.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult DeleteLink(int id, int platformId, bool response, string responseMessage)
        {
            var dataLinkImplementation = _dataLinkImplementationService.Get(id);
            _dataLinkImplementationService.Delete(dataLinkImplementation);

            return PartialView("../../NTDLIP/Views/DataLink/_EditDataLinksModal", CreateEditDataLinksModel(platformId, response, responseMessage));
        }

        private IEnumerable<UpdateDataLinkListItemViewModel> CreateEditDataLinksModel(int id, bool response, string responseMessage)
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

            return viewModel;
        }
    }
}