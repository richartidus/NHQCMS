using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;
using Nato.Cms.App.Web.Models.Nations;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Actions for interacting with the status of <see cref="ActionItem"/>.
    /// </summary>
    public class ActionItemStatusController : CmsController
    {
        /// <summary>
        /// List of meetings that have meeting action items still open.
        /// </summary>
        private readonly List<Meeting> _meetingsWithOpenActionItems = new List<Meeting>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemStatusController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public ActionItemStatusController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets or sets the current users nationality.
        /// </summary>
        private DocumentOwner DocumentOwner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is the user a Hod or a Manager.
        /// </summary>
        private bool IsAuthorized { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a HoD.
        /// </summary>
        private bool IsHeadOfDelegation { get; set; }

        /// <summary>
        /// Return a partial view result of the action items for the current meeting of a group
        /// </summary>
        /// <param name="groupId">Group Id to retreive action item meetings for</param>
        /// <returns>Partial view result of the action items for the current meeting of a gorup</returns>
        [GroupSideBar("groupId", GroupIdSource.GroupId)]
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "groupId")]
        public PartialViewResult ActionItemsPartial(int groupId)
        {
            var result = default(PartialViewResult);
            var group = GetRepository<CapabilityTeam>().Get(groupId);
            if (group != null)
            {
                try
                {
                    var meetingID = group.CurrentMeeting.Id;
                    var actionItems = GetActionItems(meetingID);
                    result = PartialView("~/Views/ActionItemStatus/_ActionItemStatus.cshtml", actionItems);
                }
                catch (NoCurrentMeetingException)
                {
                    Logger.Info(string.Format("No meetings available for group id {0}", groupId));
                    result = PartialView("~/Views/ActionItemStatus/_ActionItemStatus.cshtml", null);
                }
            }
            else
            {
                ViewBag.ErrorMessage = "The group requested does not exist.";
                ViewBag.Title = "Error";
                result = PartialView("ErrorAlert");
            }

            return result;
        }

        /// <summary>
        /// Gets a list of action item statuses.
        /// </summary>
        /// <param name="groupId">Database ID of <see cref="Group"/> the action items are for.</param>
        /// <returns>View containing list of action item statuses.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "groupId")]
        [GroupSideBar("groupId", GroupIdSource.GroupId)]
        public ActionResult ActionItemStatusList(int groupId)
        {
            var result = default(ActionResult);
            var group = GetRepository<Group>().Get(groupId);
            if (group != null)
            {
                var meetingId = 0;

                try
                {
                    meetingId = group.CurrentMeeting.Id;
                    result = RedirectToAction("Index", "ActionItemStatus", new { id = meetingId });
                }
                catch (NoCurrentMeetingException)
                {
                    Logger.Info(string.Format("No meetings available for group id {0}", groupId));
                    result = View("Index", null);
                }
            }

            return result;
        }

        /// <summary>
        /// Adds a response to an action item.
        /// </summary>
        /// <param name="viewModel">Details of the response to add.</param>
        /// <returns>JSON with result of addition.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "ActionItemId", GroupIdSource.MeetingActionItemId)]
        public JsonResult AddResponse(AddResponseViewModel viewModel)
        {
            var response = new SaveResultViewModel();
            var meetingActionItem =
                GetRepository<MeetingActionItem>().Get(ai => ai.Id == viewModel.ActionItemId).FirstOrDefault();
            var actionItemNations =
                GetRepository<ActionItemNations>().Get().Where(ain => ain.MeetingActionItemId == meetingActionItem.Id);
            var includedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == true));
            var excludedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == false));

            DetermineUser(meetingActionItem.MeetingId);

            IsAuthorized = IsEligibleForResponding(meetingActionItem, includedNations, excludedNations);

            if (!DoesResponseAlreadyExist(viewModel) && IsAuthorized)
            {
                try
                {
                    SaveResponse(viewModel);
                    response.Success = true;
                }
                catch (EntityException ex)
                {
                    response.ExceptionMessage = ex.Message;
                }
            }
            else
            {
                if (!IsAuthorized)
                {
                    response.ExceptionMessage = "You can no longer respond to this Action Item";
                }
                else
                {
                    response.ExceptionMessage = "Document already exists as response";
                }
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Exempts a nation from an action item response.
        /// </summary>
        /// <param name="id">Database ID of the action item to exempt from.</param>
        /// <returns>JSON with result of exemption.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", GroupIdSource.MeetingActionItemId)]
        public JsonResult ExemptSelf(int id)
        {
            var response = new SaveResultViewModel();
            var user = GetCurrentUser();
            var actionItemNation = GetRepository<ActionItemNations>()
                .Get(ain => ain.MeetingActionItem.Id == id)
                .Where(ain => ain.NationId == user.GetParticipatingEntity().Id)
                .FirstOrDefault();

            var actionItemResponse = default(ActionItemNations);
            if (actionItemNation == null)
            {
                actionItemResponse = new ActionItemNations
                {
                    IsIncluded = false,
                    NationId = user.GetParticipatingEntity().Id,
                    MeetingActionItemId = id
                };
            }
            else
            {
                actionItemResponse = actionItemNation;
                actionItemResponse.IsIncluded = false;
            }

            try
            {
                GetRepository<ActionItemNations>().Save(actionItemResponse);
                response.Success = true;
            }
            catch (EntityException ex)
            {
                response.ExceptionMessage = ex.Message;
            }

            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the documents based on the filter provided.
        /// </summary>
        /// <param name="filter">A specific group and type.</param>
        /// <returns>List of documents based on the filter.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "ActionItemId", GroupIdSource.MeetingActionItemId)]
        public JsonResult GetDocumentsBasedOnGroupAndType(FilterDocumentsViewModel filter)
        {
            return Json(GenerateDocumentViewModel(filter), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns all the documents for a given Action Item.
        /// Currently used on the Respond page to populate existing Documents when the page is loaded.
        /// </summary>
        /// <param name="id">The <see cref="ActionItem"/> Id.</param>
        /// <returns>JSON result of all the document names.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", GroupIdSource.MeetingActionItemId)]
        public JsonResult GetDocumentsForActionItemForRespond(int id)
        {
            return Json(GetDocumentNamesSubmittedForActionItem(id), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Given a particular meeting and HoD, return the outstanding Action Items.
        /// </summary>
        /// <param name="id">The Meeting Id</param>
        /// <returns>An ActionItemResponse view model.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "id", GroupIdSource.MeetingId)]
        [GroupSideBar("id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        public ActionResult Index(int id)
        {
            var actionItemListViewModel = GetActionItems(id);
            return View("Index", actionItemListViewModel);
        }

        /// <summary>
        /// Gets view to response to an action item.
        /// </summary>
        /// <param name="id">Database ID of the meeting action item.</param>
        /// <returns>View to respond to an action item.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", GroupIdSource.MeetingActionItemId)]
        [GroupSideBar("id", GroupIdSource.MeetingActionItemId)]
        public ActionResult Respond(int id)
        {
            var meetingId = GetRepository<MeetingActionItem>()
                .Get(ai => ai.Id == id)
                .Select(ai => ai.MeetingId)
                .FirstOrDefault();

            // Required to see if user is still valid to respond.
            DetermineUser(meetingId);

            var actionItem =
                CreateActionItemResponseViewModel(GetRepository<MeetingActionItem>().Get(mai => mai.Id == id))
                    .FirstOrDefault();
            var documentTypeViewModel = GenerateDocumentTypeViewModel();
            var groupsViewModel = GenerateGroupViewModel();
            var viewModel = new RespondActionItemViewModel
            {
                ActionItem = actionItem,
                DocumentTypes = documentTypeViewModel,
                Groups = groupsViewModel,
                CurrentGroup =
                    GetRepository<MeetingActionItem>().Get(mai => mai.Id == id).FirstOrDefault().Meeting.GroupId,
            };

            return View("Respond", viewModel);
        }

        /// <summary>
        /// Return a boolean value as to whether the action has an open meeting
        /// </summary>
        /// <param name="item">Meeting Action Item to check whether an open meeting exists</param>
        /// <returns>Boolean value as to wehther the Action has an open meeting</returns>
        private bool ActionHasOpenMeeting(MeetingActionItem item)
        {
            return item.Meeting.Status == MeetingStatus.Open;
        }

        /// <summary>
        /// Contains a list of all Action Items for the given meeting and any other data related to the Meeting Action Item Status List view.
        /// </summary>
        /// <param name="actionItemsForMeeting">The list of Action Items.</param>
        /// <param name="meeting">The meeting being viewed.</param>
        /// <returns>Model to be passed though to the Index view.</returns>
        private ActionItemListViewModel CreateActionItemListViewModel(
            IEnumerable<MeetingActionItem> actionItemsForMeeting,
            Meeting meeting)
        {
            var meetingListHelper = new MeetingListHelper();
            var meetings = meetingListHelper.GetListOfNewMeetingsForGroup(meeting.Group);
            var actionItems = CreateActionItemResponseViewModel(actionItemsForMeeting);
            var actionItemListViewModel = new ActionItemListViewModel
            {
                ActionItems = actionItems.OrderByDescending(a => a.MeetingNumber),
                MeetingsWithOpenActionItems = _meetingsWithOpenActionItems,
                Meetings = meetings,
                IsHeadOfDelegation = IsHeadOfDelegation,
                MeetingBeingViewed = meeting
            };
            return actionItemListViewModel;
        }

        /// <summary>
        /// Generates Action Items for the Action Item List view model.
        /// </summary>
        /// <param name="actionItemsForMeeting">Domain model for Action Items.</param>
        /// <returns>View model list.</returns>
        private List<MeetingActionItemStatusListViewModel> CreateActionItemResponseViewModel(
            IEnumerable<MeetingActionItem> actionItemsForMeeting)
        {
            var actionItemResponseViewModel = new List<MeetingActionItemStatusListViewModel>();
            foreach (var meetingActionItem in actionItemsForMeeting)
            {
                var actionItemNations =
                    GetRepository<ActionItemNations>()
                        .Get()
                        .Where(ain => ain.MeetingActionItemId == meetingActionItem.Id);
                var includedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == true));
                var excludedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == false));
                var actionItemStatus = new MeetingActionItemStatusListViewModel
                {
                    Id = meetingActionItem.Id,
                    ActionItemDescription = meetingActionItem.Description,
                    ActionItemNumber = meetingActionItem.ActionItem.ActionItemNumber,
                    CanRespond = IsEligibleForResponding(meetingActionItem, includedNations, excludedNations),
                    Deadline = meetingActionItem.Deadline.ToShortDateString(),
                    ExemptActionees = excludedNations.ToList(),
                    IncludedActionees = includedNations.ToList(),
                    IncludeAll = meetingActionItem.All,
                    MeetingNumber = meetingActionItem.ActionItem.Meeting.Number,
                    SilenceProcedure = meetingActionItem.SilenceProcedure,
                    NationsAndSCs = meetingActionItem.All,
                    DocumentNames = GetDocumentsSubmittedForActionItem(meetingActionItem.ActionItem.Id),
                    MeetingActionItemRaisedAt = meetingActionItem.ActionItem.Meeting,
                    OpenClosed = meetingActionItem.OpenClosed,
                };
                KeepTrackOfMeetingsWithOpenActionItems(meetingActionItem.ActionItem.Meeting);
                actionItemResponseViewModel.Add(actionItemStatus);
            }

            return actionItemResponseViewModel;
        }

        /// <summary>
        /// Figures out whether the user is a Head of Delegation or not.
        /// Manipulates members <see cref="IsHeadOfDelegation"/> and <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="id">The Id of a Meeting for the users Group.</param>
        private void DetermineUser(int id)
        {
            var currentUser = GetCurrentUser();
            var group = GetGroupForMeeting(id);
            IsUserHeadOfDelegation(currentUser, group);
        }

        /// <summary>
        /// Checks if a document has already been added to an Action Item.
        /// </summary>
        /// <param name="viewModel">Data from the view.</param>
        /// <returns>True if the document already exists.</returns>
        private bool DoesResponseAlreadyExist(AddResponseViewModel viewModel)
        {
            var result = default(bool);
            var documents = GetRepository<ActionItemResponse>()
                .Get(r => r.MeetingActionItemId == viewModel.ActionItemId);
            foreach (var document in documents)
            {
                if (document.RevisionId == viewModel.RevisionId)
                {
                    result = true;
                }
            }

            return result;
        }

        /// <summary>
        /// Generates a list of Document Types in view model format.
        /// </summary>
        /// <returns>The Id and Name of each document type in view model format. Only <see cref="PaperDocumentType"/> are returned.</returns>
        private SelectList GenerateDocumentTypeViewModel()
        {
            var documentTypes = GetRepository<PaperDocumentType>().Get();
            documentTypes = documentTypes.OrderBy(dt => dt.Name);
            return new SelectList(documentTypes, "Id", "Name");
        }

        /// <summary>
        /// Builds up a view model for a File Revision aka a Document.
        /// Includes the Group and Document type along with the File Revision Id and Title.
        /// </summary>
        /// <param name="filter">Filters to use for the view.</param>
        /// <returns>Document View Model.</returns>
        private List<DocumentViewModel> GenerateDocumentViewModel(FilterDocumentsViewModel filter)
        {
            var documentsViewModel = new List<DocumentViewModel>();
            var user = GetCurrentUser();
            var documents = GetRepository<Document>().Get()
                .Where(fr => fr.Originator.Id == user.GetParticipatingEntity().Id && !(fr is ImsDocument));

            foreach (var document in documents)
            {
                var latestRevision = document.GetLatestPublishedRevision();
                if (latestRevision != null)
                {
                    if (latestRevision.Meeting.Group.Id == filter.DocumentGroup &&
                        document.Type.Id == filter.DocumentType)
                    {
                        documentsViewModel.Add(
                            new DocumentViewModel
                            {
                                FileRevisionId = latestRevision.Id,
                                FileRevisionTitle = document.Title,
                            });
                    }
                }
            }

            documentsViewModel = documentsViewModel.OrderBy(d => d.FileRevisionTitle).ToList();
            return documentsViewModel;
        }

        /// <summary>
        /// Generates a list of Groups as a view model.
        /// </summary>
        /// <returns>Groups, in view model form.</returns>
        private SelectList GenerateGroupViewModel()
        {
            var groups = GetRepository<Group>().Get();
            groups = groups.OrderBy(g => g.Name);
            return new SelectList(groups, "Id", "Name");
        }

        /// <summary>
        /// Public method for retrieving a list of outstanding Action Items.
        /// Created for accessing in other controllers
        /// </summary>
        /// <param name="id">The Meeting Id to retrieve action items for</param>
        /// <returns>An ActionItemListView Model of outstanding Action Items </returns>
        [RequireInGroup("id", GroupIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", GroupIdSource.MeetingId)]
        private ActionItemListViewModel GetActionItems(int id)
        {
            DetermineUser(id);
            var currentMeeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            var actionItemsForMeeting = GetAllActionItemsForGivenMeeting(id);
            var meetingHasRecord = GetRepository<Report>().Get(r => r.MeetingId == id).Any();

            // Uses the meetingHasRecord boolean value to filter the action items
            actionItemsForMeeting = actionItemsForMeeting.Where(ai => (ai.AgendaItemId == null) == meetingHasRecord);

            var actionItemListViewModel = CreateActionItemListViewModel(actionItemsForMeeting, currentMeeting);
            var userParticipatingEntity = GetCurrentUser().GetParticipatingEntity();
            actionItemListViewModel.ActionItems = actionItemListViewModel.ActionItems
                .Where(actionItem => actionItem.IncludeAll
                || actionItem.IncludedActionees.Any(actionee => actionee.Id == userParticipatingEntity.Id)
                || actionItem.ExemptActionees.Any(actionee => actionee.Id == userParticipatingEntity.Id));

            if (currentMeeting != null)
            {
                var meetingNumber = currentMeeting.Number;
                var meetingGroup = currentMeeting.Group.Name;
                actionItemListViewModel.DocumentTitle = NumberOrdinal.Ordinal(meetingNumber) + " " + meetingGroup;
                actionItemListViewModel.ParticipatingEntity = GetCurrentUser().GetParticipatingEntity().Abbreviation;
            }

            return actionItemListViewModel;
        }

        /// <summary>
        /// Each meeting will have a list of Action Items. These can be returned for a given Meeting by passing in the Id of the Meeting.
        /// </summary>
        /// <param name="id">The Id of a Meeting.</param>
        /// <returns>All Action Items for a given Meeting.</returns>
        private IEnumerable<MeetingActionItem> GetAllActionItemsForGivenMeeting(int id)
        {
            var actionItemsForMeeting = GetRepository<MeetingActionItem>().Get(mai => mai.MeetingId == id);
            return actionItemsForMeeting;
        }

        /// <summary>
        /// All documents submitted for all the Meetings that the Action Item has been open for.
        /// Selects only the name of the document.
        /// </summary>
        /// <param name="actionItemId">Database ID of the action item to get documents for.</param>
        /// <returns>List of revision view models.</returns>
        private List<RevisionViewModel> GetDocumentNamesSubmittedForActionItem(int actionItemId)
        {
            var returnable = new List<RevisionViewModel>();
            var result = GetRepository<ActionItemResponse>()
                .Get(air => air.MeetingActionItem.Id == actionItemId)
                .OrderBy(air => air.Revision.Document.Title)
                .ToList();

            // Get the group from the Meeting Action Item.
            var group = GetRepository<MeetingActionItem>().Get(actionItemId).Meeting.Group;

            // Get the Group's current meeting, used to determine whether the item was added at this Meeting.
            var meeting = GetRepository<Meeting>().GetCurrentMeeting(group);

            foreach (var item in result)
            {
                var revisionItem = new RevisionViewModel(item.Revision)
                {
                    AddedAtThisMeeting = item.ItemWasAddedAtMeeting(meeting)
                };

                returnable.Add(revisionItem);
            }

            return returnable;
        }

        /// <summary>
        /// All documents submitted for all the Meetings that the Action Item has been open for.
        /// </summary>
        /// <param name="actionItemId">The Id of the Action Item the Meeting Action Item belongs to.</param>
        /// <returns>All the submitted documents for an Action Item.</returns>
        private List<ActionItemResponse> GetDocumentsSubmittedForActionItem(int actionItemId)
        {
            return GetRepository<ActionItemResponse>()
                .Get(air => air.MeetingActionItem.ActionItem.Id == actionItemId)
                .OrderBy(air => air.Revision.Document.Title)
                .ToList();
        }

        /// <summary>
        /// Returns the Group for a Meeting.
        /// </summary>
        /// <param name="id">The Id of a meeting.</param>
        /// <returns>The Group related to that Meeting.</returns>
        private Group GetGroupForMeeting(int id)
        {
            var group = GetRepository<Meeting>()
                .Get(m => m.Id == id)
                .Select(m => m.Group)
                .FirstOrDefault();
            return group;
        }

        /// <summary>
        /// Return a boolean value as to whether the action is currently open
        /// </summary>
        /// <param name="item">Action to determine whether is open</param>
        /// <returns>Boolean value as to whether the action is currently open</returns>
        private bool IsActionOpen(MeetingActionItem item)
        {
            return item.OpenClosed;
        }

        /// <summary>
        /// Return a boolean value as to whether the deadline for the Meeting Action Item is before the current date and time
        /// </summary>
        /// <param name="item">Item to determine whether the deadline is before the current date</param>
        /// <returns>Boolean value as to whether the deadline for the Meeting Action Item is before the current date and time</returns>
        private bool IsBeforeDeadline(MeetingActionItem item)
        {
            return item.Deadline >= DateTime.UtcNow;
        }

        /// <summary>
        /// Figures out if the Head of Delegation is eligible to respond to the given Action Item. This is completed by looking to see whether
        /// the HoD is included under "All Nations and SCs", or is in the Included Actionees list. Though, if the HoD is in the Excluded Nations
        /// list then no Eligibility can be sort.
        /// </summary>
        /// <param name="actionItem">The action item being checked.</param>
        /// <param name="includedNations">Nations to include.</param>
        /// <param name="excludedNations">Nations to exclude.</param>
        /// <returns>True if user is eligible for responding.</returns>
        private bool IsEligibleForResponding(
            MeetingActionItem actionItem,
            IEnumerable<NationViewModel> includedNations,
            IEnumerable<NationViewModel> excludedNations)
        {
            var targetGroup = actionItem.Meeting.Group;
            var hasPermission = CurrentUserHasGroupPermission(targetGroup, Permission.MeetingsActionItemResponse);
            return hasPermission && IsActionOpen(actionItem) && IsBeforeDeadline(actionItem)
                   && UserNationCanView(includedNations, excludedNations, actionItem)
                   && ActionHasOpenMeeting(actionItem);
        }

        /// <summary>
        /// Checks to see if the User is a HoD, if so, sets <see cref="IsHeadOfDelegation"/> to True and <see cref="DocumentOwner"/> to the current users Nationality.
        /// </summary>
        /// <param name="currentUser">Value of <see cref="CmsController.GetCurrentUser"/>.</param>
        /// <param name="group">Value of <see cref="GetGroupForMeeting"/>.</param>
        private void IsUserHeadOfDelegation(User currentUser, Group group)
        {
            if (group.IsActiveWithRole(currentUser, AccountRole.HeadOfDelegation))
            {
                IsHeadOfDelegation = true;
                DocumentOwner = currentUser.GetParticipatingEntity();
            }
        }

        /// <summary>
        /// Keeps track of the meetings with action items that open
        /// </summary>
        /// <param name="meeting">A meeting from an Action Item.</param>
        private void KeepTrackOfMeetingsWithOpenActionItems(Meeting meeting)
        {
            if (!_meetingsWithOpenActionItems.Contains(meeting))
            {
                _meetingsWithOpenActionItems.Add(meeting);
            }
        }

        /// <summary>
        /// Given a list of nations, return a View Model representation of the data.
        /// </summary>
        /// <param name="nations">The list of Database Domain models.</param>
        /// <returns>View Model representation of nations containing the Id of the Domain model and the Nation Abbreviation.</returns>
        private IEnumerable<NationViewModel> PopulateNationsViewModel(IEnumerable<ActionItemNations> nations)
        {
            var nationsViewModel = new List<NationViewModel>();
            if (nations.Count() > uint.MinValue)
            {
                foreach (var nation in nations)
                {
                    nationsViewModel.Add(
                        new NationViewModel
                        {
                            Abbreviation = nation.DocumentOwner.Abbreviation,
                            Id = nation.DocumentOwner.Id
                        });
                }
            }

            return nationsViewModel;
        }

        private void SaveResponse(AddResponseViewModel viewModel)
        {
            var group = GetRepository<MeetingActionItem>().Get(viewModel.ActionItemId).Meeting.Group;
            var response = new ActionItemResponse
            {
                UserId = GetCurrentUser().Id,
                MeetingActionItemId = viewModel.ActionItemId,
                RevisionId = viewModel.RevisionId,
                IntroducedAtMeeting = GetRepository<Meeting>().GetCurrentMeeting(group)
            };
            GetRepository<ActionItemResponse>().Save(response);
        }

        /// <summary>
        /// Returns a boolean value as to whether included nations can view the document, and excluded cannot.
        /// </summary>
        /// <param name="includedNations">List of Included Nations that can view the document</param>
        /// <param name="excludedNations">List of excluded Nations that cannot view the document</param>
        /// <param name="item">Action Item that the nation is requesting access to</param>
        /// <returns>Boolean value as to whether included nations can view the document, and excluded cannot.</returns>
        private bool UserNationCanView(
            IEnumerable<NationViewModel> includedNations,
            IEnumerable<NationViewModel> excludedNations,
            MeetingActionItem item)
        {
            bool isEligibleForResponding = false;
            var user = GetCurrentUser();
            var representingBody = user.GetParticipatingEntity();
            if (representingBody != null)
            {
                if (item.All)
                {
                    isEligibleForResponding = true;
                }
                else
                {
                    foreach (var nation in includedNations)
                    {
                        if (nation.Id == representingBody.Id)
                        {
                            isEligibleForResponding = true;
                        }
                    }
                }

                foreach (var nation in excludedNations)
                {
                    if (nation.Id == representingBody.Id)
                    {
                        isEligibleForResponding = false;
                    }
                }
            }

            return isEligibleForResponding;
        }
    }
}
