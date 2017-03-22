using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MeetingDocument;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for displaying/generating the Movement Record.
    /// </summary>
    public class MovementRecordController : CmsController
    {
        /// <summary>
        /// Service to use when creating a Movement Record document.
        /// </summary>
        private readonly MovementRecordFactory _movementRecordDocumentFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        public MovementRecordController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _movementRecordDocumentFactory = new MovementRecordFactory(unitOfWork);
        }

        /// <summary>
        /// Determines the current Movement Record to show for the <see cref="Group"/>.
        /// </summary>
        /// <param name="groupId">The <see cref="Group"/> to lookup.</param>
        /// <returns>The current Movement Record to show for the <see cref="Group"/>.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "groupId")]
        public ActionResult Index(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);

            // Does the group have a current meeting?
            if (group.HasCurrentMeeting)
            {
                return RedirectToAction("MovementRecord", new { id = group.CurrentMeeting.Id });
            }
            else
            {
                var errorView = new ErrorAlertView
                {
                    Title = $"No Open Meetings for {group.Name}",
                    Message = "There are no open meetings associated with this group."
                };
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Generates and downloads the Movement Record HTML view, with navigation tions.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the HTML view for.</param>
        /// <returns>The generated Movement Record HTML view, with navigation options.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult MovementRecord(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var model = _movementRecordDocumentFactory.GenerateModel(meeting);
            var viewModel = new MovementRecordViewModel(meeting, model);

            return View(viewModel);
        }

        /// <summary>
        /// Generates and downloads the Movement Record word document.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the document for.</param>
        /// <returns>The generated Movement Record word document.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult MovementRecordWordDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var model = _movementRecordDocumentFactory.GenerateModel(meeting);
            var wordDocument = MeetingDocumentFactory.CreateMovementRecordWordDocument(model);

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }
    }
}
