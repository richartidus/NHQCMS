using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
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
        [RequireMeetingAgendaReleasability("id")]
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
        [RequireMeetingAgendaReleasability("id")]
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
        [RequireMeetingAgendaReleasability("id")]
        public ActionResult ActionPartial(int id)
        {
            var sectionHeaders = GetRepository<SectionHeader>().Get(s => s.Meeting.Id == id);

            if (sectionHeaders != null)
            {
                sectionHeaders.ToList()
                    .ForEach(
                        section => section.AgendaItems.ToList()
                            .ForEach(
                                agendaItem => agendaItem.AgendActionItems = GetRepository<MeetingActionItem>()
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
        [RequireMeetingAgendaReleasability("id")]
        public ActionResult GetRecordOfMeetingDocumentPartial(int id)
        {
            var recordOfMeeting = GetRepository<Report>().Get(r => r.Meeting.Id == id).FirstOrDefault();

            if (recordOfMeeting != null)
            {
                recordOfMeeting.ReportSectionHeaders.ToList()
                    .ForEach(
                        section => section.ReportAgendaItems.ToList()
                            .ForEach(
                                agendaItem => agendaItem.ActionItems = GetRepository<MeetingActionItem>()
                                    .Get(m => m.ReportAgendaItem.Id == agendaItem.Id).ToList()));
            }

            return PartialView("_Document", recordOfMeeting);
        }

        /// <summary>
        /// Returns all the meetings thus to allow a user to change the document to another meetings document.
        /// </summary>
        /// <returns></returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id")]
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
        [RequireMeetingAgendaReleasability("id")]
        public ActionResult GetAgendaWordDocument(int id)
        {
            var document = GetRepository<Agenda>().Get(a => a.MeetingId == id).FirstOrDefault();

            if (document == null)
            {
                document = new Agenda { Meeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault() };
            }

            var meetingActionItems =
                GetRepository<MeetingActionItem>().Get(mai => mai.Meeting.Id == id && mai.AgendaItemId != null);

            foreach (var meetingActionItem in meetingActionItems)
            {
                meetingActionItem.ListOfNations =
                    GetRepository<ActionItemNations>()
                        .Get(nation => nation.MeetingActionItemId == meetingActionItem.Id)
                        .ToList();
            }

            document.SectionHeaders = GetAgendaMeeting(id).ToList();

            var releasability = GetAgendaWordDocumentReleasability(id);

            AgendaWordDocument wordDoc = AgendaDocumentFactory.CreateStandardAgendaDocument(
                document,
                releasability,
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
        [RequireMeetingAgendaReleasability("id")]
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

        private string GetAgendaWordDocumentReleasability(int meetingId)
        {
            var returnValue = default(string);

            var agendaReleasability = GetRepository<AgendaReleasability>().Get()
                .FirstOrDefault(ar => ar.Meeting.Id == meetingId);

            if (agendaReleasability == null)
            {
                returnValue = "NATO Only";
            }
            else
            {
                returnValue = agendaReleasability.Releasability.DisplayName;
            }

            return returnValue;
        }

        private int GetPreviousMeeting(int id)
        {
            var meetingCurrentDate = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault().Start;
            return GetRepository<Meeting>().Get(m => m.Start < meetingCurrentDate).OrderBy(m => m.Start).First().Id;
        }

        private MeetingDocumentViewModel ConvertAgendaMeetingToViewModel(IEnumerable<SectionHeader> agendaMeetings)
        {
            if (agendaMeetings.Count() <= uint.MinValue)
            {
                throw new NullReferenceException();
            }

            var meetingDocumentViewModel = CreateAgendaMeetingDocumentViewModel(agendaMeetings);
            return meetingDocumentViewModel;
        }

        private MeetingDocumentViewModel CreateAgendaMeetingDocumentViewModel(IEnumerable<SectionHeader> agendaMeetings)
        {
            var meetingNumber = agendaMeetings.FirstOrDefault().Meeting.Number;
            var meetingId = agendaMeetings.FirstOrDefault().MeetingId;
            var group = agendaMeetings.FirstOrDefault().Meeting.Group.Name;
            var headings = GetRepository<SectionHeader>().Get(s => s.MeetingId == meetingId);
            var headingsViewModel = new List<HeadingViewModel>();
            CreateAgendaHeadings(headings, headingsViewModel);
            var meetingDocumentViewModel = CreateAgendaDocumentViewModel(meetingNumber, group, headingsViewModel);
            return meetingDocumentViewModel;
        }

        private static MeetingDocumentViewModel CreateAgendaDocumentViewModel(
            int meetingNumber,
            string group,
            List<HeadingViewModel> headingsViewModel)
        {
            var meetingDocumentViewModel = new MeetingDocumentViewModel
            {
                DocumentTitle = AddOrdinal(meetingNumber) + " " + group + " Meeting Agenda",
                Heading = headingsViewModel
            };
            return meetingDocumentViewModel;
        }

        private void CreateAgendaHeadings(IEnumerable<SectionHeader> headings, List<HeadingViewModel> headingsViewModel)
        {
            foreach (var heading in headings.OrderBy(h => h.Position))
            {
                var subHeadings = GetRepository<AgendaItem>().Get(a => a.SectionHeaderId == heading.Id);
                var subHeadingsViewModel = new List<SubHeadingViewModel>();
                CreateAgendaSubHeading(subHeadings, subHeadingsViewModel);
                AddAgendaHeadingViewModel(headingsViewModel, heading, subHeadingsViewModel);
            }
        }

        private static void AddAgendaHeadingViewModel(
            List<HeadingViewModel> headingsViewModel,
            SectionHeader heading,
            List<SubHeadingViewModel> subHeadingsViewModel)
        {
            headingsViewModel.Add(
                new HeadingViewModel
                {
                    Heading = heading.Name,
                    SubHeading = subHeadingsViewModel
                });
        }

        private void CreateAgendaSubHeading(
            IEnumerable<AgendaItem> subHeadings,
            List<SubHeadingViewModel> subHeadingsViewModel)
        {
            foreach (var subHeading in subHeadings.OrderBy(s => s.Position))
            {
                var references = GetRepository<AgendaReferences>().Get(r => r.AgendaItemId == subHeading.Id);
                var referencesViewModel = new List<DocumentReferencesViewModel>();
                var actions = GetRepository<AgendaAction>().Get(r => r.Agenda_Item_Id == subHeading.Id);
                var actionsViewModel = new List<DocumentActionsViewModel>();
                ConvertAgendaReferenceToViewModel(references, referencesViewModel);
                var actionItems = GetRepository<MeetingActionItem>().Get(ai => ai.AgendaItemId == subHeading.Id);
                ConvertAgendaActionToViewModel(actions, actionItems, actionsViewModel);
                AddAgendaSubHeading(subHeadingsViewModel, subHeading, referencesViewModel, actionsViewModel);
            }
        }

        private static void AddAgendaSubHeading(
            List<SubHeadingViewModel> subHeadingsViewModel,
            AgendaItem subHeading,
            List<DocumentReferencesViewModel> referencesViewModel,
            List<DocumentActionsViewModel> actionsViewModel)
        {
            subHeadingsViewModel.Add(
                new SubHeadingViewModel
                {
                    SubHeading = subHeading.Name,
                    Actions = actionsViewModel,
                    References = referencesViewModel,
                });
        }

        private static void ConvertAgendaActionToViewModel(
            IEnumerable<AgendaAction> actions,
            IEnumerable<MeetingActionItem> meetingActionItems,
            List<DocumentActionsViewModel> actionsViewModel)
        {
            foreach (var action in actions.OrderBy(a => a.Position))
            {
                actionsViewModel.Add(
                    new DocumentActionsViewModel
                    {
                        Title = action.Description
                    });
            }

            foreach (
                var actionItem in meetingActionItems.OrderBy(a => a.Meeting.Number).ThenBy(b => b.AgendaItem.Position))
            {
                if (actionItem.ActionItem.Meeting.Number == actionItem.Meeting.Number)
                {
                    actionsViewModel.Add(
                        new DocumentActionsViewModel
                        {
                            Title =
                                "New " + actionItem.Meeting.Group.Name + " Action Item: " + "(" +
                                actionItem.ActionItem.Meeting.Number + "/" + actionItem.ActionItem.ActionItemNumber +
                                ")"
                        });
                }
                else
                {
                    actionsViewModel.Add(
                        new DocumentActionsViewModel
                        {
                            Title =
                                "Action Item: " + "(" + actionItem.ActionItem.Meeting.Number + "/" +
                                actionItem.ActionItem.ActionItemNumber + ")"
                        });
                }
            }
        }

        private static void ConvertAgendaReferenceToViewModel(
            IEnumerable<AgendaReferences> references,
            List<DocumentReferencesViewModel> referencesViewModel)
        {
            foreach (var reference in references.OrderBy(r => r.Position))
            {
                referencesViewModel.Add(
                    new DocumentReferencesViewModel
                    {
                        Title = reference.Revision.Document.Title,
                        RevisionId = reference.Revision.Id,
                    });
            }
        }

        private MeetingDocumentViewModel ConvertRecordOfMeetingToViewModel(
            IEnumerable<ReportSectionHeader> recordOfMeeting)
        {
            if (recordOfMeeting.Count() <= uint.MinValue)
            {
                throw new NullReferenceException();
            }

            var meetingDocumentViewModel = CreateRecordOfMeetingDocument(recordOfMeeting);
            return meetingDocumentViewModel;
        }

        private MeetingDocumentViewModel CreateRecordOfMeetingDocument(IEnumerable<ReportSectionHeader> recordOfMeeting)
        {
            var meetingNumber = recordOfMeeting.FirstOrDefault().Report.Meeting.Number;
            var meetingId = recordOfMeeting.FirstOrDefault().Report.MeetingId;
            var group = recordOfMeeting.FirstOrDefault().Report.Meeting.Group.Name;
            var headings = GetRepository<ReportSectionHeader>().Get(s => s.Report.MeetingId == meetingId);
            var headingsViewModel = new List<HeadingViewModel>();
            CreateRecordOfMeetingHeading(headings, headingsViewModel);
            var meetingDocumentViewModel = CreateRecordOfMeetingDocument(meetingNumber, group, headingsViewModel);
            return meetingDocumentViewModel;
        }

        private static MeetingDocumentViewModel CreateRecordOfMeetingDocument(
            int meetingNumber,
            string group,
            List<HeadingViewModel> headingsViewModel)
        {
            var meetingDocumentViewModel = new MeetingDocumentViewModel
            {
                DocumentTitle = AddOrdinal(meetingNumber) + " " + group + " Record of Meeting",
                Heading = headingsViewModel
            };
            return meetingDocumentViewModel;
        }

        private void CreateRecordOfMeetingHeading(
            IEnumerable<ReportSectionHeader> headings,
            List<HeadingViewModel> headingsViewModel)
        {
            foreach (var heading in headings.OrderBy(h => h.Position))
            {
                var subHeadings = GetRepository<ReportAgendaItem>().Get(a => a.ReportSectionHeaderId == heading.Id);
                var subHeadingsViewModel = new List<SubHeadingViewModel>();
                CreateRecordOfMeetingSubHeading(subHeadings, subHeadingsViewModel);
                AddRecordOfMeetingHeadingsViewModel(headingsViewModel, heading, subHeadingsViewModel);
            }
        }

        private void CreateRecordOfMeetingSubHeading(
            IEnumerable<ReportAgendaItem> subHeadings,
            List<SubHeadingViewModel> subHeadingsViewModel)
        {
            foreach (var subHeading in subHeadings.OrderBy(s => s.Position))
            {
                var references = GetRepository<ReportReference>().Get(r => r.ReportAgendaItemId == subHeading.Id);
                var referencesViewModel = new List<DocumentReferencesViewModel>();
                var actions = GetRepository<ReportAction>().Get(r => r.ReportAgendaItemId == subHeading.Id);
                var actionItems = GetRepository<MeetingActionItem>().Get(ai => ai.ReportAgendaItemId == subHeading.Id);
                var actionsViewModel = new List<DocumentActionsViewModel>();
                CreateRecordOfMeetingReferences(references, referencesViewModel);
                CreateRecordOfMeetingActions(actions, actionItems, actionsViewModel);
                AddRecordOfMeetingSubHeading(subHeadingsViewModel, subHeading, referencesViewModel, actionsViewModel);
            }
        }

        private static void AddRecordOfMeetingHeadingsViewModel(
            List<HeadingViewModel> headingsViewModel,
            ReportSectionHeader heading,
            List<SubHeadingViewModel> subHeadingsViewModel)
        {
            headingsViewModel.Add(
                new HeadingViewModel
                {
                    Heading = heading.Name,
                    Strike = heading.IsDeleted,
                    FreeText = heading.FreeText,
                    SubHeading = subHeadingsViewModel
                });
        }

        private static void AddRecordOfMeetingSubHeading(
            List<SubHeadingViewModel> subHeadingsViewModel,
            ReportAgendaItem subHeading,
            List<DocumentReferencesViewModel> referencesViewModel,
            List<DocumentActionsViewModel> actionsViewModel)
        {
            subHeadingsViewModel.Add(
                new SubHeadingViewModel
                {
                    SubHeading = subHeading.Name,
                    Actions = actionsViewModel,
                    References = referencesViewModel,
                    Strike = subHeading.IsDeleted,
                    FreeText = subHeading.FreeText
                });
        }

        private static void CreateRecordOfMeetingActions(
            IEnumerable<ReportAction> actions,
            IEnumerable<MeetingActionItem> meetingActionItems,
            List<DocumentActionsViewModel> actionsViewModel)
        {
            foreach (var action in actions.OrderBy(a => a.Order))
            {
                actionsViewModel.Add(
                    new DocumentActionsViewModel
                    {
                        Title = action.Description,
                        Strike = action.IsDeleted,
                        FreeText = action.FreeText,
                        Status = action.Status
                    });
            }

            foreach (var actionItem in meetingActionItems
                .OrderBy(a => a.Meeting.Number).ThenBy(b => b.ActionItem.ActionItemNumber))
            {
                if (actionItem.ActionItem.Meeting.Number == actionItem.Meeting.Number)
                {
                    actionsViewModel.Add(
                        new DocumentActionsViewModel
                        {
                            Title =
                                "New " + actionItem.Meeting.Group.Name + " Action Item: " + "(" +
                                actionItem.ActionItem.Meeting.Number + "/" + actionItem.ActionItem.ActionItemNumber +
                                ")",
                            Strike = actionItem.Status == "Discussed" ? true : false,
                            Status = actionItem.Status
                        });
                }
                else
                {
                    actionsViewModel.Add(
                        new DocumentActionsViewModel
                        {
                            Title =
                                "Note the status of " + actionItem.Meeting.Group.Name + " Action Item: " + "(" +
                                actionItem.ActionItem.Meeting.Number + "/" + actionItem.ActionItem.ActionItemNumber +
                                ")",
                        });
                }
            }
        }

        private static void CreateRecordOfMeetingReferences(
            IEnumerable<ReportReference> references,
            List<DocumentReferencesViewModel> referencesViewModel)
        {
            foreach (var reference in references.OrderBy(r => r.Order))
            {
                referencesViewModel.Add(
                    new DocumentReferencesViewModel
                    {
                        Title = reference.Revision.Document.Title,
                        RevisionId = reference.Revision.Id,
                        Strike = reference.IsDeleted,
                        FreeText = reference.FreeText
                    });
            }
        }

        /// <summary>
        /// Appends Ordinal to a number.
        /// </summary>
        /// <param name="num">The number to modify.</param>
        /// <returns>The number with Ordinal appended.</returns>
        private static string AddOrdinal(int num)
        {
            if (num <= 0)
            {
                return num.ToString();
            }

            switch (num % 100)
            {
                case 11:
                case 12:
                case 13:
                    return num + "th";
            }

            switch (num % 10)
            {
                case 1:
                    return num + "st";
                case 2:
                    return num + "nd";
                case 3:
                    return num + "rd";
                default:
                    return num + "th";
            }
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
        /// Gets a Record of Meeting from the database where the ROM is for a given Meeting.
        /// </summary>
        private IEnumerable<ReportSectionHeader> GetRecordOfMeeting(int meetingId)
        {
            return GetRepository<ReportSectionHeader>()
                .Get(r => r.Report.MeetingId == meetingId);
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
