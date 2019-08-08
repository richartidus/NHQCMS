using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MeetingDocument;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Agenda;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Generator for agenda/record of meeting web views.
    /// </summary>
    public class MeetingDocumentController : CmsController
    {
        /// <summary>
        /// Service to use when working with <see cref="Agenda"/> entities.
        /// </summary>
        private readonly AgendaService _agendaService;

        /// <summary>
        /// Service to use when working with <see cref="Record"/> entities.
        /// </summary>
        private readonly RecordService _recordService;

        /// <summary>
        /// Service for interacting with entities that inherit <see cref="BaseReference"/>.
        /// </summary>
        private readonly BaseReferenceService<BaseReference> _baseReferenceService;

        /// <summary>
        /// Service for working with document revisions.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        /// <param name="baseReferenceService">Service for interacting with entities that inherit <see cref="BaseReference"/>.</param>
        /// <param name="documentRevisionService">Service for working with document revisions.</param>
        public MeetingDocumentController(
            ILogger logger,
            UnitOfWork unitOfWork,
            BaseReferenceService<BaseReference> baseReferenceService,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _agendaService = new AgendaService(unitOfWork);
            _recordService = new RecordService(unitOfWork);
            _baseReferenceService = baseReferenceService ?? throw new ArgumentNullException(nameof(baseReferenceService));
            _documentRevisionService = documentRevisionService ?? throw new ArgumentNullException(nameof(documentRevisionService));
        }

        /// <summary>
        /// Generates and downloads the Agenda HTML view, with navigation options.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the HTML view for.</param>
        /// <returns>The generated Agenda HTML view, with navigation options.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult Agenda(int id)
        {
            var returnResult = default(ActionResult);

            try
            {
                var meeting = GetRepository<Meeting>().Get(id);
                returnResult = View("Agenda", new MeetingDocumentViewModel(meeting));
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Meeting Not Found.",
                    Message = "No Meeting could be found."
                };
                returnResult = errorView.ErrorViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Determines the current Agenda to show for the <see cref="Group"/>.
        /// </summary>
        /// <param name="id">The <see cref="Group"/> to lookup.</param>
        /// <returns>The current Agenda to show for the <see cref="Group"/>.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id")]
        public ActionResult AgendaByGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);

            // Does the group have a current meeting?
            if (group.HasCurrentMeeting)
            {
                // Default to showing the current meeting.
                var defaultMeeting = group.CurrentMeeting;

                // Does the current meeting not have an agenda, but we do have previous meetings instead?
                if (defaultMeeting.Agenda == null && defaultMeeting.PreviousMeeting != null)
                {
                    // Attempt to default to the previous meeting instead, as this should have an agenda.
                    defaultMeeting = defaultMeeting.PreviousMeeting;
                }

                return RedirectToAction("Agenda", "MeetingDocument", new { id = defaultMeeting.Id });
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
        /// Generates and downloads the Agenda HTML view.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the HTML view for.</param>
        /// <returns>The generated Agenda HTML view.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetAgendaPartial(int id)
        {
            var viewModel = new AgendaPreviewViewModel(_agendaService.GetEagerLoadedForPreview(id));
            return PartialView("_ReportPreview", viewModel);
        }

        /// <summary>
        /// Generates and downloads the Agenda word document.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the document for.</param>
        /// <returns>The generated Agenda word document.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetAgendaDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var wordDocument = MeetingDocumentFactory.CreateAgendaWordDocument(meeting);

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Generates and downloads the Record of Meeting HTML view, with navigation options.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the HTML view for.</param>
        /// <returns>The generated Record of Meeting HTML view, with navigation options.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult RecordOfMeeting(int id)
        {
            var returnResult = default(ActionResult);

            try
            {
                var meeting = GetRepository<Meeting>().Get(id);
                returnResult = View("RecordOfMeeting", new MeetingDocumentViewModel(meeting));
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Meeting Not Found.",
                    Message = "No Meeting could be found."
                };
                returnResult = errorView.ErrorViewResult;
            }

            return returnResult;
        }

        /// <summary>
        /// Determines the current Record of Meeting to show for the <see cref="Group"/>.
        /// </summary>
        /// <param name="id">The <see cref="Group"/> to lookup.</param>
        /// <returns>The current Record of Meeting to show for the <see cref="Group"/>.</returns>
        [RequireInGroup("id", ResolverIdSource.GroupId)]
        public ActionResult RecordOfMeetingByGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);

            // Does the group have a current meeting?
            if (group.HasCurrentMeeting)
            {
                // Default to showing the current meeting.
                var defaultMeeting = group.CurrentMeeting;

                // Does the current meeting not have a record, but we do have previous meetings instead?
                if (defaultMeeting.RecordOfMeeting == null && defaultMeeting.PreviousMeeting != null)
                {
                    // Attempt to default to the previous meeting instead, as this should have a record.
                    defaultMeeting = defaultMeeting.PreviousMeeting;
                }

                return RedirectToAction("RecordOfMeeting", "MeetingDocument", new { id = defaultMeeting.Id });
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
        /// Generates and downloads the Record of Meeting HTML view.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the HTML view for.</param>
        /// <returns>The generated Record of Meeting HTML view.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetRecordOfMeetingPartial(int id)
        {
            var viewModel = new RecordPreviewViewModel(_recordService.GetEagerLoadedForPreview(id));
            return PartialView("_ReportPreview", viewModel);
        }

        /// <summary>
        /// Generates and downloads the Record of Meeting word document.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the document for.</param>
        /// <returns>The generated Record of Meeting word document.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetRecordOfMeetingDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var wordDocument = MeetingDocumentFactory.CreateRecordOfMeetingWordDocument(meeting);

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Downloads a referenced document revision.
        /// </summary>
        /// <param name="id">Database ID of the <see cref="BaseReference"/> containing the revision to download.</param>
        /// <returns>File stream of the requested revision document.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.BaseReferenceId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.BaseReferenceId)]
        public ActionResult ViewReferencedRevision(int id)
        {
            var result = default(ActionResult);

            try
            {
                var reference = _baseReferenceService.Get(id);
                var revision = reference.Revision;

                var revisionFile = revision.PublishedFile;

                var documentStream = _documentRevisionService.PublishedFileStream(revision, revisionFile, GetCurrentUser(), true, true);

                result = new FileStreamResult(documentStream, revisionFile.Type.ContentType)
                {
                    FileDownloadName = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName)
                };
            }
            catch (EntityNotFoundException)
            {
                result = HttpNotFound($"View published - revision {id} could not be found.");
            }
            catch (ReleasabilityException exception)
            {
                Logger.Warn($"View published - could not open revision {id}. Releasability server error: {exception.Message}");

                result = GetDocumentAccessDeniedErrorView().ErrorViewResult;
            }
            catch (RevisionFileNotFoundException exception)
            {
                Logger.Warn($"View published - could not open revision {id}. SharePoint server error: {exception.Message}");

                var errorView = new ErrorAlertView
                {
                    Title = "Electronic Copy Not Found",
                    Message = "The electronic copy of the requested document could not be found."
                };
                result = errorView.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Gets an <see cref="ErrorAlertView"/> containing an error message for when a
        /// <see cref="User"/> is denied access to a document.
        /// </summary>
        /// <returns><see cref="ErrorAlertView"/> containing document access denied error message.</returns>
        private ErrorAlertView GetDocumentAccessDeniedErrorView()
        {
            return new ErrorAlertView
            {
                Title = "Access Denied",
                Message = "You cannot access this document.",
                Description = "Access has been restricted based on your account information."
            };
        }
    }
}
