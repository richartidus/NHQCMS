using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.RecordActionComments.ManageModal;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling <see cref="RecordActionComment"/>s.
    /// </summary>
    public class RecordActionCommentController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAction"/> entities.
        /// </summary>
        private readonly RecordActionService _recordActionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionCommentController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public RecordActionCommentController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _recordActionService = new RecordActionService(unitOfWork);
        }

        /// <summary>
        /// Gets a modal to manage the <see cref="RecordActionComment"/>s of a <see cref="RecordAction"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="RecordAction"/> to manage comments for.</param>
        /// <returns>Modal contents to manage comments.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.MeetingsManage, "id", ResolverIdSource.BaseActionId)]
        public PartialViewResult ManageModal(int id)
        {
            var viewModel = new ManageModalViewModel(_recordActionService.Get(id));
            return PartialView("_ManageModal", viewModel);
        }
    }
}