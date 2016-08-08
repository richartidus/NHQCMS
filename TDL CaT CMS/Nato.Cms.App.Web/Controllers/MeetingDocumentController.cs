using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "None")]
    public class MeetingDocumentController : CmsController
    {
        private UnitOfWork unitOfWork;

        public MeetingDocumentController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            this.unitOfWork = unitOfWork;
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

            try
            {
                var latestMeeting = group.Meetings
                    .OrderByDescending(meeting => meeting.Start).FirstOrDefault();

                if (latestMeeting == null)
                {
                    throw new EntityNotFoundException(
                        string.Format("Group {0} has no meetings.", group.Name));
                }

                view = RedirectToAction("Action", "MeetingDocument", new { id = latestMeeting.Id });
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = string.Format("No meetings for {0}", group.Name),
                    Message = "There are no meetings associated with this group."
                };
                view = errorView.ErrorViewResult;
            }

            return view;
        }

        /// <summary>
        /// Return the view for viewing an Agenda report.
        /// </summary>
        /// <param name="id">Id of the meeting that the Agenda report is for.</param>
        /// <returns>The Agenda Report view.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult Action(int id)
        {
            ViewBag.MeetingId = id;
            return View();
        }

        /// <summary>
        /// Returns a Record of Meeting as a HTML document.
        /// </summary>
        /// <param name="id">The Meeting.</param>
        /// <returns>Whole view, e.g. for linking to from the navigation.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult RecordOfMeeting(int id)
        {
            ViewBag.MeetingId = id;
            return GetCurrentReport(id);
        }

        /// <summary>
        /// Return the Record of Meeting view, accessed via the SideBar where only the GroupId is available.
        /// </summary>
        /// <param name="id">Id of the Group that the user is currently in.</param>
        /// <returns>MeetingDocument view or ErrorResult depending if a Meeting was found.</returns>
        [RequireInGroup("id", GroupIdSource.GroupId)]
        public ActionResult RecordOfMeetingByGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);
            if (group.Meetings.Any())
            {
                var defaultMeeting = group.Meetings
                    .OrderByDescending(m => m.Start)
                    .Where(m => m.Status == MeetingStatus.Closed || m.Status == MeetingStatus.Open)
                    .FirstOrDefault();
                return RedirectToAction("RecordOfMeeting", "MeetingDocument", new { id = defaultMeeting.Id });
            }
            else
            {
                var errorView = new ErrorAlertView();
                errorView.Message = "There are no meetings associated with this group.";
                errorView.Title = string.Concat("No Meetings for ", group.Name);
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// The partial view for an Agenda.
        /// </summary>
        /// <param name="id">The Meeting pertaining to the Agenda.</param>
        /// <returns>Responsible for returning a partial view with the converted domain to view model.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult ActionPartial(int id)
        {
            var sectionHeaders = GetRepository<SectionHeader>().Get(s => s.Meeting.Id == id);

            if (sectionHeaders != null)
            {
                sectionHeaders.ToList()
                    .ForEach(
                        section => section.AgendaItems.ToList()
                            .ForEach(
                                agendaItem => agendaItem.AgendActionItems = GetRepository<AgendaActionItem>()
                                    .Get(m => m.AgendaItem.Id == agendaItem.Id).ToList()));
            }

            return PartialView("_AgendaDocument", sectionHeaders);
        }

        /// <summary>
        /// Returns a Record of Meeting HTML view.
        /// </summary>
        /// <param name="id">The Meeting pertaining to the Agenda.</param>
        /// <returns>Responsible for returning a partial view with the converted domain to view model.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult GetRecordOfMeetingDocumentPartial(int id)
        {
            var recordOfMeeting = GetRepository<Report>().Get(r => r.Meeting.Id == id).FirstOrDefault();

            if (recordOfMeeting != null)
            {
                recordOfMeeting.ReportSectionHeaders.ToList()
                    .ForEach(
                        section => section.ReportAgendaItems.ToList()
                            .ForEach(
                                agendaItem => agendaItem.ActionItems = GetRepository<RecordActionItem>()
                                    .Get(m => m.ReportAgendaItem.Id == agendaItem.Id).ToList()));
            }

            return PartialView("_Document", recordOfMeeting);
        }

        /// <summary>
        /// Returns all the meetings thus to allow a user to change the document to another meetings document.
        /// </summary>
        /// <returns></returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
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
        /// Used to produce the Agenda Word document which is then downloaded to the users computer.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult GetAgendaWordDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);
            var document = GetRepository<Agenda>().Get(a => a.Meeting.Id == meeting.Id).FirstOrDefault();

            if (document == null)
            {
                document = new Agenda { Meeting = meeting };
            }

            var meetingActionItems =
                GetRepository<AgendaActionItem>().Get(mai => mai.Meeting.Id == meeting.Id && mai.AgendaItemId != null);

            document.SectionHeaders = GetAgendaMeeting(id).ToList();

            AgendaWordDocument wordDoc = AgendaDocumentFactory.CreateStandardAgendaDocument(
                document,
                meeting.Releasability.DisplayName,
                meetingActionItems);

            return new FileStreamResult(
                wordDoc.GetStream(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDoc.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Used to produce the Record of Meeting Word document which is then downloaded to the users computer.
        /// </summary>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult GetRecordOfMeetingDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var wordDocument = AgendaDocumentFactory.CreateRecordOfMeetingWordDocument(meeting, unitOfWork);

            return new FileStreamResult(
                wordDocument.GetStream(),
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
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
                .Get(sh => sh.MeetingId == meetingId);
            if (sectionHeader == null)
            {
                sectionHeader = new List<SectionHeader>();
            }

            return sectionHeader;
        }

        /// <summary>
        /// Returns the current report for the meeting provided.
        /// </summary>
        /// <param name="id">Id of the meeting to retrieve the report for.</param>
        /// <returns>Current report for the meeting.</returns>
        private ActionResult GetCurrentReport(int id)
        {
            var returnResult = default(ActionResult);
            var meeting = GetRepository<Meeting>().Get(id);
            if (meeting != null)
            {
                var report = GetRepository<Report>().Get(rep => rep.Meeting.Id == id).FirstOrDefault();
                if (report == null)
                {
                    returnResult = RedirectToAction("Action", new { id = id });
                }
                else
                {
                    returnResult = View("RecordOfMeeting");
                }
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
    }
}
