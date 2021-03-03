using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.ActionItemStatusList;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Actions for interacting with the status of <see cref="BaseActionItem"/>.
    /// </summary>
    public class ActionItemStatusController : CmsController
    {
        /// <summary>
        /// Builder for <see cref="ActionItemStatusViewModel"/> entities.
        /// </summary>
        private readonly ActionItemStatusViewModelBuilder _actionItemStatusViewModelBuilder;

        /// <summary>
        /// Service for <see cref="BaseActionItem"/>.
        /// </summary>
        private readonly BaseActionItemService<BaseActionItem> _baseActionItemService;

        /// <summary>
        /// Service for <see cref="DocumentOwner"/>.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Service for working with an <see cref="ActionItemResponse"/>.
        /// </summary>
        private readonly ActionItemResponseService _actionItemResponseService;

        /// <summary>
        /// Service for interacting with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemStatusController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointWebService">Sharepoint web service.</param>
        /// <param name="baseActionItemService">Injected action item service.</param>
        /// <param name="documentOwnerService">Injected document owner service.</param>
        /// <param name="actionItemResponseService">Injected action item response service.</param>
        /// <param name="meetingService">Intjected meeting service.</param>
        public ActionItemStatusController(
            ILogger logger,
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            BaseActionItemService<BaseActionItem> baseActionItemService,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            ActionItemResponseService actionItemResponseService,
            IMeetingService meetingService)
            : base(logger, unitOfWork)
        {
            _actionItemStatusViewModelBuilder = new ActionItemStatusViewModelBuilder(PermissionChecker);
            _baseActionItemService = baseActionItemService
                ?? throw new ArgumentNullException(nameof(baseActionItemService), "Cannot be null.");
            _documentOwnerService = documentOwnerService
                ?? throw new ArgumentNullException(nameof(documentOwnerService), "Cannot be null.");
            _actionItemResponseService = actionItemResponseService
                ?? throw new ArgumentNullException(nameof(actionItemResponseService), "Cannot be null.");
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null.");
        }

        /// <summary>
        /// Return a partial view result of the action items for the current meeting of a group
        /// </summary>
        /// <param name="groupId">Group Id to retreive action item meetings for</param>
        /// <returns>Partial view result of the action items for the current meeting of a gorup</returns>
        [GroupSideBar("groupId", ResolverIdSource.GroupId)]
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "groupId")]
        public PartialViewResult ActionItemsPartial(int groupId)
        {
            var result = default(PartialViewResult);
            var group = GetRepository<Group>().Get(groupId);
            if (group != null)
            {
                try
                {
                    var meetingId = group.CurrentMeeting.Id;
                    var actionItems = GetActionItems(meetingId, true);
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
        /// Retrieve all of the active action items for the current user's groups.
        /// </summary>
        /// <returns>Partial view result with all of the active action items for the current user's groups.</returns>
        [HttpGet]
        public PartialViewResult ActionItemAllGroupsPartial()
        {
            var groupsForUser = GetCurrentUser().Accounts.Select(account => account.Group);
            List<ActionItemListViewModel> actionItemViewModels = new List<ActionItemListViewModel>();

            foreach (var group in groupsForUser)
            {
                if (group.HasCurrentMeeting)
                {
                    var meetingId = group.CurrentMeeting.Id;
                    actionItemViewModels.Add(GetActionItems(meetingId, true));
                }
            }

            return PartialView("~/Views/ActionItemStatus/_ActionItemAllGroups.cshtml", actionItemViewModels);
        }

        /// <summary>
        /// Gets a list of action item statuses.
        /// </summary>
        /// <param name="groupId">Database ID of <see cref="Group"/> the action items are for.</param>
        /// <returns>View containing list of action item statuses.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "groupId")]
        [GroupSideBar("groupId")]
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
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "ActionItemId", ResolverIdSource.BaseActionItemId)]
        public JsonResult AddResponse(AddResponseViewModel viewModel)
        {
            var response = new SaveResultViewModel();

            var meetingActionItem = GetRepository<BaseActionItem>().Get(viewModel.ActionItemId);

            var isAuthorized = IsEligibleForResponding(meetingActionItem);

            if (!DoesResponseAlreadyExist(viewModel) && isAuthorized)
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
                if (!isAuthorized)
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
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", ResolverIdSource.BaseActionItemId)]
        public JsonResult ExemptSelf(int id)
        {
            var response = new SaveResultViewModel();
            var actionItemExemptingFrom = GetRepository<BaseActionItem>().Get(id);

            actionItemExemptingFrom.SelfExemptActionee(GetCurrentUser().GetDocumentOwner(actionItemExemptingFrom.Meeting.Group));
            GetRepository<BaseActionItem>().Save(actionItemExemptingFrom);

            response.Success = true;
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the documents based on the filter provided.
        /// </summary>
        /// <param name="filter">A specific group and type.</param>
        /// <returns>List of documents based on the filter.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, nameof(FilterDocumentsViewModel.ActionItemId), ResolverIdSource.BaseActionItemId)]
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
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult GetResponsesForActionItem(int id)
        {
            var actionItem = GetRepository<BaseActionItem>().Get(id);
            var viewModel = _actionItemStatusViewModelBuilder
                 .SetCurrentUser(GetCurrentUser())
                 .SetActionItem(actionItem)
                 .Build();

            return PartialView("~/Views/ActionItemStatus/_ActionItemStatusResponses.cshtml", viewModel);
        }

        /// <summary>
        /// Gets the modal contents for confirming the removal of a response from a meeting action item.
        /// </summary>
        /// <param name="responseId">ID of the <see cref="ActionItemResponse"/>.</param>
        /// <returns>Modal contents with conformation form to remove the <see cref="ActionItemResponse"/>.</returns>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "responseId", ResolverIdSource.ActionItemResponseId)]
        public PartialViewResult DeleteActionItemResponseModal(int responseId)
        {
            var response = GetRepository<ActionItemResponse>().Get(responseId);
            var viewModel = new DeleteActionItemResponseViewModel(response);

            return PartialView("_DeleteActionItemResponseModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="ActionItemResponse"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.GroupsManage, nameof(DeleteActionItemResponseViewModel.ResponseId), ResolverIdSource.ActionItemResponseId)]
        public PartialViewResult DeleteActionItemResponseModal(DeleteActionItemResponseViewModel viewModel)
        {
            var response = GetRepository<ActionItemResponse>().Get(viewModel.ResponseId);
            _actionItemResponseService.Delete(response);

            return default(PartialViewResult);
        }

        /// <summary>
        /// Given a particular meeting and HoD, return the outstanding Action Items.
        /// </summary>
        /// <param name="id">The Meeting Id</param>
        /// <returns>An ActionItemResponse view model.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "id", ResolverIdSource.MeetingId)]
        [GroupSideBar("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult Index(int id)
        {
            var actionItemListViewModel = GetActionItems(id, false);
            return View("Index", actionItemListViewModel);
        }

        /// <summary>
        /// Gets the modal contents for confirming the removal of an exempt actionee from the <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="exemptActioneeId">ID of the exempt actionee.</param>
        /// <param name="actionItemId">ID of the <see cref="BaseActionItem"/>.</param>
        /// <returns>Modal contents with conformation form to remove an exempt actionee.</returns>
        /// <remarks>
        /// An actionee is a type of <see cref="DocumentOwner"/>.
        /// </remarks>
        [HttpGet]
        [RequireInGroupWithPermission(Permission.GroupsManage, "actionItemId", ResolverIdSource.BaseActionItemId)]
        public PartialViewResult DeleteActioneeFromExemptList(int exemptActioneeId, int actionItemId)
        {
            var exemptActionee = _documentOwnerService.Get(exemptActioneeId);
            var actionItem = _baseActionItemService.Get(actionItemId);
            var viewModel = new DeleteActioneeFromExemptListViewModel(exemptActionee, actionItem);
            return PartialView("_DeleteActioneeFromExemptListModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an exempt actionee.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        /// <remarks>
        /// An actionee is a type of <see cref="DocumentOwner"/>.
        /// </remarks>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.GroupsManage, nameof(DeleteActioneeFromExemptListViewModel.ActionItemId), ResolverIdSource.BaseActionItemId)]
        public PartialViewResult DeleteAgendaActionItemModal(DeleteActioneeFromExemptListViewModel viewModel)
        {
            var actionItem = _baseActionItemService.Get(viewModel.ActionItemId);
            var actionee = _documentOwnerService.Get(viewModel.ActioneeId);
            actionItem.RemoveSelfExemptActionee(actionee);
            _baseActionItemService.Save(actionItem);

            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets view to response to an action item.
        /// </summary>
        /// <param name="id">Database ID of the meeting action item.</param>
        /// <returns>View to respond to an action item.</returns>
        [RequireInGroupWithPermission(Permission.MeetingsActionItemResponse, "id", ResolverIdSource.BaseActionItemId)]
        [GroupSideBar("id", ResolverIdSource.BaseActionItemId)]
        public ActionResult Respond(int id)
        {
            var actionItemRespondingTo = GetRepository<BaseActionItem>().Get(id);

            _actionItemStatusViewModelBuilder.SetCurrentUser(GetCurrentUser());
            _actionItemStatusViewModelBuilder.SetActionItem(actionItemRespondingTo);

            var documentTypeViewModel = GenerateDocumentTypeViewModel();
            var groupsViewModel = GenerateGroupViewModel();
            var viewModel = new RespondActionItemViewModel
            {
                ActionItem = _actionItemStatusViewModelBuilder.Build(),
                DocumentTypes = documentTypeViewModel,
                Groups = groupsViewModel,
                CurrentGroup = actionItemRespondingTo.Meeting.Group.Id
            };

            return View("Respond", viewModel);
        }

        /// <summary>
        /// Returns the word document based on a meeting.
        /// </summary>
        /// <param name="id">A meeting Id</param>
        /// <returns>The Meeting Action Item status list Word document for the given meeting.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetActionItemStatusWordDocument(int id)
        {
            var meeting = GetRepository<Meeting>().Get(id);

            var wordDocument = MeetingDocumentFactory.CreateActionItemStatusListWordDocument(meeting, GetActionItemsForMeeting(meeting));

            return new FileStreamResult(wordDocument.GetStream(), "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDocument.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Contains a list of all Action Items for the given meeting and any other data related to the Meeting Action Item Status List view.
        /// </summary>
        /// <param name="actionItemsForMeeting">The list of Action Items.</param>
        /// <param name="meeting">The meeting being viewed.</param>
        /// <returns>Model to be passed though to the Index view.</returns>
        private ActionItemListViewModel CreateActionItemListViewModel(
            IEnumerable<BaseActionItem> actionItemsForMeeting,
            Meeting meeting)
        {
            var actionItems = CreateActionItemResponseViewModel(actionItemsForMeeting);
            var actionItemListViewModel = new ActionItemListViewModel(meeting)
            {
                ActionItems = actionItems,
                MeetingsWithOpenActionItems = actionItemsForMeeting.Select(actionItem => actionItem.MeetingRaisedAt).Distinct()
            };
            return actionItemListViewModel;
        }

        /// <summary>
        /// Generates Action Items for the Action Item List view model.
        /// </summary>
        /// <param name="actionItemsForMeeting">Domain model for Action Items.</param>
        /// <returns>View model list.</returns>
        private IEnumerable<ActionItemStatusViewModel> CreateActionItemResponseViewModel(
            IEnumerable<BaseActionItem> actionItemsForMeeting)
        {
            var actionItemStatusListViewModels = new List<ActionItemStatusViewModel>();
            foreach (var actionItem in actionItemsForMeeting)
            {
                var viewModel = _actionItemStatusViewModelBuilder
                     .SetCurrentUser(GetCurrentUser())
                     .SetActionItem(actionItem)
                     .Build();

                actionItemStatusListViewModels.Add(viewModel);
            }

            return actionItemStatusListViewModels;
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
                .Get(r => r.ActionItem.Id == viewModel.ActionItemId);
            foreach (var document in documents)
            {
                if (document.Revision.Id == viewModel.RevisionId)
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
            var group = GetRepository<Group>().Get(filter.DocumentGroup);
            var actionItem = GetRepository<BaseActionItem>().Get(filter.ActionItemId);
            var documents = new List<Document>();
            if (filter.LimitToLastTwoMeetings)
            {
                documents = GetRepository<Document>().Get()
                    .Where(fr => fr.Originator.Id == user.GetDocumentOwner(group).Id &&
                        fr.Type.Id == filter.DocumentType &&
                            (fr.Revisions.Where(r => r.Meeting.Number == actionItem.Meeting.Number &&
                                r.Status == RevisionStatus.Approved).Any() ||
                            fr.Revisions.Where(r => r.Meeting.Number == actionItem.Meeting.Number - 1 &&
                                r.Status == RevisionStatus.Approved).Any()))
                    .OrderByDescending(d => d.Id)
                    .ToList();
            }
            else
            {
                documents = GetRepository<Document>().Get()
                    .Where(fr => fr.Originator.Id == user.GetDocumentOwner(group).Id &&
                        fr.Type.Id == filter.DocumentType &&
                        fr.Revisions.Where(r => r.Status == RevisionStatus.Approved).Any())
                    .OrderByDescending(d => d.Id)
                    .ToList();
            }

            documentsViewModel.AddRange(documents.Select(d => new DocumentViewModel
            {
                FileRevisionId = d.Revisions.FirstOrDefault(r => r.RevisionNumber == d.Revisions.Max(mr => mr.RevisionNumber)).Id,
                FileRevisionTitle = d.DocumentName
            }));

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
        /// <param name="filterByUser">Whether to filter list shown by user.</param>
        /// <returns>An ActionItemListView Model of outstanding Action Items </returns>
        [RequireInGroup("id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        private ActionItemListViewModel GetActionItems(int id, bool filterByUser)
        {
            var currentMeeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            var actionItemsForMeeting = GetAllActionItemsForGivenMeeting(currentMeeting);

            var actionItemListViewModel = CreateActionItemListViewModel(actionItemsForMeeting, currentMeeting);

            if (filterByUser)
            {
                var userParticipatingEntity = GetCurrentUser().GetDocumentOwner(_meetingService.Get(id).Group);
                actionItemListViewModel.ActionItems = actionItemListViewModel.ActionItems
                    .Where(actionItem =>
                        actionItem.IncludeAll
                        || actionItem.IncludedActionees.Any(actionee => actionee.Id == userParticipatingEntity.Id)
                        || actionItem.ExemptActionees.Any(actionee => actionee.Id == userParticipatingEntity.Id));
            }

            if (currentMeeting != null)
            {
                var meetingNumber = currentMeeting.Number;
                var meetingGroup = currentMeeting.Group.Name;
                actionItemListViewModel.DocumentTitle = $"{NumberOrdinal.Ordinal(meetingNumber)} {meetingGroup} Meeting Action Item Status List";
                actionItemListViewModel.ParticipatingEntity = GetCurrentUser().GetDocumentOwner(currentMeeting.Group).Abbreviation;
                actionItemListViewModel.UserIsGroupManager = GetCurrentUser().GetRoleInGroup(currentMeeting.Group) == AccountRole.GroupManager;
            }

            // Update title if filter specific to user.
            if (filterByUser)
            {
                actionItemListViewModel.DocumentTitle = "My Action Items";

                if (currentMeeting != null)
                {
                    var meetingNumber = currentMeeting.Number;
                    var meetingGroup = currentMeeting.Group.Name;
                    actionItemListViewModel.DocumentTitle = $"My Action Items for the {NumberOrdinal.Ordinal(meetingNumber)} {meetingGroup} Meeting";
                }
            }
            return actionItemListViewModel;
        }

        /// <summary>
        /// Each meeting will have a list of Action Items. These can be returned for a given Meeting by passing in the Id of the Meeting.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to get the action items for.</param>
        /// <returns>All Action Items for a given Meeting.</returns>
        /// <remarks>Returns the <see cref="AgendaActionItem"/>s if there is no record of meeting yet.</remarks>
        private IEnumerable<BaseActionItem> GetAllActionItemsForGivenMeeting(Meeting meeting)
        {
            var actionItemsForMeeting = default(IEnumerable<BaseActionItem>);

            if (meeting.RecordOfMeeting == null)
            {
                actionItemsForMeeting = GetRepository<AgendaActionItem>()
                    .Get()
                    .Where(agendaActionItem => agendaActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(agendaActionItem => agendaActionItem.Number);
            }
            else
            {
                actionItemsForMeeting = GetRepository<RecordActionItem>()
                    .Get()
                    .Where(recordActionItem => recordActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(recordActionItem => recordActionItem.Number);
            }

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
                .Get(air => air.ActionItem.Id == actionItemId)
                .OrderBy(air => air.Revision.Document.Title)
                .ToList();

            // Get the group from the Meeting Action Item.
            var group = GetRepository<BaseActionItem>().Get(actionItemId).Meeting.Group;

            // Get the Group's current meeting, used to determine whether the item was added at this Meeting.
            var meeting = GetRepository<Meeting>().GetCurrentMeeting(group);

            foreach (var item in result)
            {
                var revisionItem = new RevisionViewModel(item.Revision)
                {
                    AddedAtThisMeeting = item.Meeting.Id == meeting.Id
                };

                returnable.Add(revisionItem);
            }

            return returnable;
        }

        /// <summary>
        /// Figures out if the Head of Delegation is eligible to respond to the given Action Item. This is completed by looking to see whether
        /// the HoD is included under "All Nations and SCs", or is in the Included Actionees list. Though, if the HoD is in the Excluded Nations
        /// list then no Eligibility can be sort.
        /// </summary>
        /// <param name="actionItem">The action item being checked.</param>
        /// <returns>True if user is eligible for responding.</returns>
        private bool IsEligibleForResponding(BaseActionItem actionItem)
        {
            var targetGroup = actionItem.Meeting.Group;
            var hasPermission = CurrentUserHasGroupPermission(targetGroup, Permission.MeetingsActionItemResponse);
            return actionItem.AcceptingResponses
                && hasPermission
                && UserNationCanView(actionItem);
        }

        private void SaveResponse(AddResponseViewModel viewModel)
        {
            var actionItem = GetRepository<BaseActionItem>().Get(viewModel.ActionItemId);
            var revision = GetRepository<Revision>().Get(viewModel.RevisionId);

            var response = new ActionItemResponse
            {
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = GetCurrentUser(),
                ActionItem = actionItem,
                Revision = revision
            };
            GetRepository<ActionItemResponse>().Save(response);
        }

        /// <summary>
        /// Returns a boolean value as to whether included nations can view the document, and excluded cannot.
        /// </summary>
        /// <param name="item">Action Item that the nation is requesting access to</param>
        /// <returns>Boolean value as to whether included nations can view the document, and excluded cannot.</returns>
        private bool UserNationCanView(BaseActionItem item)
        {
            return item.IncludeAllActionees
                || item.ExplicitlyIncludedActionees.Contains(GetCurrentUser().GetDocumentOwner(item.Meeting.Group));
        }

        /// <summary>
        /// Gets <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.</returns>
        private IEnumerable<BaseActionItem> GetActionItemsForMeeting(Meeting meeting)
        {
            var actionItemsForMeeting = default(IEnumerable<BaseActionItem>);

            if (meeting.RecordOfMeeting == null)
            {
                actionItemsForMeeting = GetRepository<AgendaActionItem>()
                    .Get()
                    .Where(agendaActionItem => agendaActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(agendaActionItem => agendaActionItem.Number);
            }
            else
            {
                actionItemsForMeeting = GetRepository<RecordActionItem>()
                    .Get()
                    .Where(recordActionItem => recordActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(recordActionItem => recordActionItem.Number);
            }

            return actionItemsForMeeting;
        }
    }
}
