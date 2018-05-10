using System;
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
        /// Builder for building <see cref="DataLinkImplementationDetail"/>s.
        /// </summary>
        private readonly DataLinkDomainModelBuilder _dataLinkDomainModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationController"/> class.
        /// </summary>
        /// <param name="logger">The logger for the <see cref="DataLinkImplementationController"/>.</param>
        /// <param name="unitOfWork">The unitOfWork for the <see cref="DataLinkImplementationController"/>.</param>
        /// <param name="dataLinkService">The service for interacting with <see cref="DataLink"/> entitites.</param>
        /// <param name="priorityService">The service for interacting with <see cref="DataLinkImplementationPriority"/> entities.</param>
        public DataLinkImplementationController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDataLinkService dataLinkService,
            IPriorityService priorityService)
            : base(logger, unitOfWork)
        {
            _dataLinkService = dataLinkService
                ?? throw new ArgumentNullException(nameof(dataLinkService));
            _priorityService = priorityService
                ?? throw new ArgumentNullException(nameof(priorityService));
        }

        /// <summary>
        /// A method that builds and returns a partial view for modifying a <see cref="DataLink"/>.
        /// </summary>
        /// <param name="dataLinkId">The Id of the <see cref="DataLink"/> to modify.</param>
        /// <param name="platformId">The Id of the <see cref="Platform"/> to include in the model.</param>
        /// <returns>A partial view.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult ModifyDataLinkModal(int dataLinkId, int platformId)
        {
            var dataLinkImplementation = _dataLinkImplementationService.Get(dataLinkId);

            var viewModel = new DataLinkModalViewModelBuilder(_dataLinkService, _priorityService)
                            .SetDataLinkImplementation(dataLinkImplementation)
                            .Build();

            viewModel.PlatformId = platformId;

            return PartialView("../../NTDLIP/Views/DataLink/_ModifyDataLink", viewModel);
        }

        /// <summary>
        /// A method that builds and returns a partial view for adding a <see cref="DataLink"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Platform"/> to add the <see cref="DataLink"/> to.</param>
        /// <param name="dataLinkId">The Id of the <see cref="DataLink"/> to add.</param>
        /// <returns>A partial view.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public PartialViewResult AddDataLinkModal(int id, int dataLinkId)
        {
            var dataLinkImplementation = UnitOfWork.GetRepository<DataLinkImplementationDetail>().Get(dataLinkId);
            var viewModel = new DataLinkModalViewModelBuilder(_dataLinkService, _priorityService)
                            .SetDataLinkImplementation(dataLinkImplementation)
                            .BuildEmpty();

            viewModel.PlatformId = id;

            return PartialView("../../NTDLIP/Views/DataLink/_AddDataLink", viewModel);
        }

        /// <summary>
        /// A method that posts the new <see cref="DataLink"/> to the database and returns the _EditDataLinksModal.cshtml.
        /// </summary>
        /// <param name="model">The model containing the data needed to post to the database.</param>
        /// <returns>A partial view.</returns>
        [HttpPost]
        [RequireInTdlCatWithPermission(Permission.NtdlipPlatformManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult SaveLink(UpdateDataLinkListItemViewModel model)
        {
            var viewModel = _dataLinkDomainModelBuilder
                .SetViewModel(model)
                .GetDomainModelParameters()
                .Build();

            _dataLinkImplementationService.Save(viewModel);

            return default(ActionResult);
        }
    }
}