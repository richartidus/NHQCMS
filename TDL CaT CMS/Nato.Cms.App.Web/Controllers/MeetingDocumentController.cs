using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.MeetingDocument;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Generator for agenda/record of meeting web views.
    /// </summary>
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    public class MeetingDocumentController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        public MeetingDocumentController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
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

            var meeting = GetRepository<Meeting>().Get(id);
            if (meeting != null)
            {
                var viewModel = new MeetingDocumentViewModel
                {
                    MeetingId = meeting.Id,
                    Meeting = meeting,
                    AvailableMeetings = new SelectList(meeting.Group.GetAllNewOpenAndClosedMeetings(), "Id", "Number")
                };
                returnResult = View("RecordOfMeeting", viewModel);
            }
            else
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
        public ActionResult GetRecordOfMeetingDocumentPartial(int id)
        {
            var recordOfMeeting = GetRepository<Report>().Get(r => r.Meeting.Id == id).FirstOrDefault();
            return PartialView("_RecordDocument", recordOfMeeting);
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
        /// Redirects to the Meeting Action method.
        /// </summary>
        /// <param name="id">The database ID of the group to get the meeting action of.</param>
        /// <returns>Redirect to meeting action if group has meetings, otherwise an error message.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id")]
        public ActionResult ActionByGroup(int id)
        {
            var view = default(ActionResult);
            var group = GetRepository<Group>().Get(id);

            // Does the group have a current meeting?
            if (group.HasCurrentMeeting)
            {
                // Default to showing hte current meeting.
                view = RedirectToAction("Action", "MeetingDocument", new { id = group.CurrentMeeting.Id });
            }
            else
            {
                var errorView = new ErrorAlertView();
                errorView.Message = "There are no open meetings associated with this group.";
                errorView.Title = string.Concat("No Open Meetings for ", group.Name);
                view = errorView.ErrorViewResult;
            }

            return view;
        }

        /// <summary>
        /// Return the view for viewing an Agenda report.
        /// </summary>
        /// <param name="id">Id of the meeting that the Agenda report is for.</param>
        /// <returns>The Agenda Report view.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult Action(int id)
        {
            ViewBag.MeetingId = id;
            return View();
        }

        /// <summary>
        /// The partial view for an Agenda.
        /// </summary>
        /// <param name="id">The Meeting pertaining to the Agenda.</param>
        /// <returns>Responsible for returning a partial view with the converted domain to view model.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult ActionPartial(int id)
        {
            var sectionHeaders = GetRepository<SectionHeader>().Get(s => s.Agenda.Meeting.Id == id);
            return PartialView("_AgendaDocument", sectionHeaders);
        }

        /// <summary>
        /// Returns all the meetings thus to allow a user to change the document to another meetings document.
        /// </summary>
        /// <returns></returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public JsonResult GetMeetings(int id)
        {
            var meetingsViewModel = new List<MeetingViewModel>();
            var group = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault().Group;
            foreach (var meeting in group.GetAllOpenAndClosedMeetings())
            {
                meetingsViewModel.Add(
                    new MeetingViewModel
                    {
                        Id = meeting.Id,
                        Number = meeting.Number,
                        Start = meeting.Start
                    });
            }

            meetingsViewModel = meetingsViewModel.OrderByDescending(m => m.Start).ToList();
            return Json(meetingsViewModel, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Generates the Agenda Word document which is then downloaded to the users computer.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> to generate the document for.</param>
        /// <returns>The generated Agenda Word document.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetAgendaWordDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var meetingAgenda = GetRepository<Agenda>().Get(a => a.Meeting.Id == meeting.Id).FirstOrDefault();
            if (meetingAgenda == null)
            {
                meetingAgenda = new Agenda { Meeting = meeting };
            }

            var meetingActionItems = GetRepository<AgendaActionItem>()
                .Get()
                .Where(mai => mai.Meeting.Id == meeting.Id && mai.AgendaItem != null);

            meetingAgenda.SectionHeaders = GetAgendaMeeting(id).ToList();

            var wordDocument = MeetingDocumentFactory.CreateStandardAgendaDocument(
                meetingAgenda,
                meeting.Releasability.DisplayName,
                meetingActionItems);

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Gets an Agenda from the database where the Agenda is for the given Meeting.
        /// </summary>
        private IEnumerable<SectionHeader> GetAgendaMeeting(int meetingId)
        {
            var sectionHeader = GetRepository<SectionHeader>()
                .Get(sh => sh.Agenda.Meeting.Id == meetingId);
            if (sectionHeader == null)
            {
                sectionHeader = new List<SectionHeader>();
            }

            return sectionHeader;
        }
    }
}
