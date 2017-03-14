using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementRecordController : CmsController
    {
        /// <summary>
        /// Service to use when creating a Movement Record document.
        /// </summary>
        private readonly MovementRecordDocumentFactory _movementRecordDocumentFactory;

        public MovementRecordController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _movementRecordDocumentFactory = new MovementRecordDocumentFactory(unitOfWork);
        }

        /// <summary>
        /// If no Meeting Id is supplied to the Index route, then the user is redirected to the latest meeting.
        /// </summary>
        /// <param name="groupId">The group Id to filter for.</param>
        /// <returns>Returns the Movement Record for the given meeting via the <see cref="MovementRecord"/> action.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "groupId")]
        public ActionResult Index(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            var newestMeetingForGroup = group.GetAllNewOpenAndClosedMeetings()
                .OrderByDescending(meeting => meeting.Start)
                .FirstOrDefault();

            return RedirectToAction("MovementRecord", new { id = newestMeetingForGroup.Id });
        }

        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult MovementRecord(int id)
        {
            var viewModel = _movementRecordDocumentFactory.PopulateViewModel(id);
            return View(viewModel);
        }

        [RequireInGroupWithPermission(Permission.DocumentsViewChangeProposalMovementRecord, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult MovementRecordWordDocument(int id, bool withLinks = false)
        {
            var wordDoc = _movementRecordDocumentFactory.GenerateMovementRecordWordDocument(id, withLinks);

            return new FileStreamResult(
                wordDoc.GetStream(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDoc.DocumentName + ".docx"
            };
        }
    }
}
