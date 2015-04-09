using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Common;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    public class ActionItemStatusController : CmsController
    {
        public ActionItemStatusController(UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(unitOfWork)
        {
            MembershipService = membershipService;
            ProfileService = profileService;
        }

        /// <summary>
        /// Used to determine the current user logged into the system, accessed by Ninject.
        /// </summary>
        IMembershipService MembershipService { get; set; }

        /// <summary>
        /// Used to determine the current user logged into the system, accessed by Ninject.
        /// </summary>
        IProfileService ProfileService { get; set; }

        /// <summary>
        /// If the current user is a HoD.
        /// </summary>
        bool IsHeadOfDelegation { get; set; }

        /// <summary>
        /// Is the user a Hod or a Manager.
        /// </summary>
        bool IsAuthorized { get; set; }

        /// <summary>
        /// The current users nationality.
        /// </summary>
        Nation Nation { get; set; }

        /// <summary>
        /// Each meeting has a number. If an Action Item is carried over to the next meeting
        /// then the original meeting number is still recorded against that Action Item.
        /// As each meeting Action Item is separated per-meeting, each Action Item meeting is kept
        /// track of so to enable an iterator to sort Action Items by their meeting number.
        /// This means this member should be manipulated using the .Distinct() method.
        /// </summary>
        List<int> meetingNumbersUsed = new List<int>();

        [RequireUserInGroupWithRoleFromActionItemAttribute("id", Account.Roles.HeadOfDelegation)]
        [GroupSideBar("id", GroupSource.ActionItem)]
        public ActionResult Respond(int id)
        {
            var actionItem = CreateActionItemResponseViewModel(GetRepository<MeetingActionItem>().Get(mai => mai.Id == id)).FirstOrDefault();

            var documentTypeViewModel = GenerateDocumentTypeViewModel();
            var groupsViewModel = GenerateGroupViewModel();
            var documentsViewModel = GenerateDocumentViewModel();

            var viewModel = new RespondActionItemViewModel
            {
                ActionItem = actionItem,
                Documents = documentsViewModel,
                DocumentTypes = documentTypeViewModel,
                Groups = groupsViewModel
            };

            return View("Respond", viewModel);
        }

        /// <summary>
        /// Generates a list of Document Types in view model format.
        /// </summary>
        /// <returns>The Id and Name of each document type in view model format. Only document types stipulated within <see cref="requiredDocumentTypes"/> are returned.</returns>
        private List<DocumentTypeViewModel> GenerateDocumentTypeViewModel()
        {
            var documentTypeViewModel = new List<DocumentTypeViewModel>();
            string[] requiredDocumentTypes = { "WorkingPaper", "InformationPaper" };
            var documentTypes = GetRepository<DocumentType>().Get(d => d.Name == requiredDocumentTypes[0] || d.Name == requiredDocumentTypes[1]);
            foreach (var documentType in documentTypes)
            {
                documentTypeViewModel.Add(new DocumentTypeViewModel
                {
                    Id = documentType.Id,
                    Name = documentType.Name
                });
            }
            return documentTypeViewModel;
        }

        /// <summary>
        /// Generates a list of Groups as a view model.
        /// </summary>
        /// <returns>Groups, in view model form.</returns>
        private List<GroupViewModel> GenerateGroupViewModel()
        {
            var groupsViewModel = new List<GroupViewModel>();
            var groups = GetRepository<Group>().Get();
            foreach (var group in groups)
            {
                groupsViewModel.Add(new GroupViewModel
                {
                    Id = group.Id,
                    Name = group.Name
                });
            }
            return groupsViewModel;
        }

        /// <summary>
        /// Builds up a view model for a File Revision aka a Document.
        /// Includes the Group and Document type along with the File Revision Id and Title.
        /// </summary>
        /// <returns>Document View Model.</returns>
        private List<DocumentViewModel> GenerateDocumentViewModel()
        {
            var documentsViewModel = new List<DocumentViewModel>();
            var fileRevisions = GetRepository<FileRevision>().Get();
            foreach (var file in fileRevisions)
            {
                documentsViewModel.Add(new DocumentViewModel
                {
                    DocumentTypeId = file.Document.DocType.Id,
                    FileRevisionId = file.Id,
                    FileRevisionTitle = file.Title,
                    GroupId = file.Meeting.GroupId
                });
            }
            return documentsViewModel;
        }

        /// <summary>
        /// Given a particular meeting and HoD, return the outstanding Action Items.
        /// </summary>
        /// <param name="id">The Meeting Id</param>
        /// <returns>An ActionItemResponse view model.</returns>
        [RequireUserInEitherGroupWithRoleFromMeetingAttribute("id", Account.Roles.Manager, Account.Roles.HeadOfDelegation)]
        [GroupSideBar("id", GroupSource.MeetingId)]
        public ActionResult Index(int id)
        {
            DetermineUser(id);
            var actionItemsForMeeting = GetAllActionItemsForGivenMeeting(id);
            var actionItemListViewModel = CreateActionItemListViewModel(actionItemsForMeeting);
            var currentMeeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            if (currentMeeting != null)
            {
                var meetingNumber = currentMeeting.Number;
                var meetingGroup = currentMeeting.Group.Name;
                actionItemListViewModel.DocumentTitle = NumberOrdinal.Ordinal(meetingNumber) + " " + meetingGroup;
            }
            return View("Index", actionItemListViewModel);
        }

        /// <summary>
        /// Contains a list of all Action Items for the given meeting and any other data related to the Meeting Action Item Status List view.
        /// </summary>
        /// <param name="actionItemsForMeeting">The list of Action Items.</param>
        /// <returns>Model to be passed though to the Index view.</returns>
        private ActionItemListViewModel CreateActionItemListViewModel(IEnumerable<MeetingActionItem> actionItemsForMeeting)
        {
            var minimumMeetingDate = new DateTime(2012, 1, 1);
            var meetings = GetMeetingsSinceGivenTime(minimumMeetingDate);
            var actionItems = CreateActionItemResponseViewModel(actionItemsForMeeting);
            var actionItemListViewModel = new ActionItemListViewModel
            {
                ActionItems = actionItems.OrderByDescending(a => a.MeetingNumber),
                MeetingNumbers = meetingNumbersUsed.Distinct(),
                Meetings = meetings,
                IsHeadOfDelegation = IsHeadOfDelegation
            };
            return actionItemListViewModel;
        }

        /// <summary>
        /// Generates Action Items for the Action Item List view model.
        /// </summary>
        /// <param name="actionItemsForMeeting">Domain model for Action Items.</param>
        /// <returns>View model list.</returns>
        private List<MeetingActionItemStatusListViewModel> CreateActionItemResponseViewModel(IEnumerable<MeetingActionItem> actionItemsForMeeting)
        {
            var actionItemResponseViewModel = new List<MeetingActionItemStatusListViewModel>();
            foreach (var actionItem in actionItemsForMeeting)
            {
                var actionItemNations = GetRepository<ActionItemNations>().Get().Where(ain => ain.MeetingActionItemId == actionItem.Id);
                var includedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == true));
                var excludedNations = PopulateNationsViewModel(actionItemNations.Where(ain => ain.IsIncluded == false));
                var actionItemStatus = new MeetingActionItemStatusListViewModel
                {
                    ActionItemDescription = actionItem.Description,
                    ActionItemNumber = actionItem.ActionItem.ActionItemNumber,
                    CanRespond = CanHeadOfDelegationRespond(actionItem, includedNations, excludedNations),
                    Deadline = actionItem.Deadline.ToShortDateString(),
                    ExemptActionees = excludedNations.ToList(),
                    IncludedActionees = includedNations.ToList(),
                    MeetingNumber = actionItem.ActionItem.Meeting.Number,
                    SilenceProcedure = actionItem.SilenceProcedure,
                    NationsAndSCs = actionItem.All,
                };
                KeepTrackOfMetingNumbersUsed(actionItem.ActionItem.Meeting.Number);
                actionItemResponseViewModel.Add(actionItemStatus);
            }
            return actionItemResponseViewModel;
        }

        /// <summary>
        /// Given a meeting number, store this in a list. The list is later processed using the Distinct() method.
        /// </summary>
        /// <param name="meetingNumber">A meeting number from an Action Item.</param>
        private void KeepTrackOfMetingNumbersUsed(int meetingNumber)
        {
            meetingNumbersUsed.Add(meetingNumber);
        }

        /// <summary>
        /// Figures out whether the user is a Head of Delegation or not.
        /// Manipulates members <see cref="IsHeadOfDelegation"/> and <see cref="Nation"/>.
        /// </summary>
        /// <param name="id">The Id of a Meeting for the users Group.</param>
        private void DetermineUser(int id)
        {
            var currentUser = GetCurrentLogedInUser();
            var group = GetGroupForMeeting(id);
            IsUserHeadOfDelegation(currentUser, group);
        }

        /// <summary>
        /// Checks to see if the User is a HoD, if so, sets <see cref="IsHeadOfDelegation"/> to True and <see cref="Nation"/> to the current users Nationality.
        /// </summary>
        /// <param name="currentUser">Value of <see cref="GetCurrentLogedInUser()"/>.</param>
        /// <param name="group">Value of <see cref="GetGroupForMeeting()"/></param>
        private void IsUserHeadOfDelegation(SystemUser currentUser, Group group)
        {
            if (currentUser.UserHasRoleInGroup(Account.Roles.HeadOfDelegation, group))
            {
                IsHeadOfDelegation = true;
                Nation = currentUser.CmsUser.Nationality;
            }
        }

        /// <summary>
        /// Figures out if the Head of Delegation is able to respond to a given Action Item.
        /// Checks if:
        ///    - is a HoD
        ///    - is either on an exempt list or past deadline
        ///    - is covered by being on either the included nations list or all nations and SCs
        /// </summary>
        /// <param name="actionItem">The given Action Item, containing data relating to All nations and SCs and the Deadline.</param>
        /// <param name="includedNations">All included Nations for the given Action Item.</param>
        /// <param name="excludedNations">All excluded Nations for the given Action Item.</param>
        /// <returns></returns>
        private bool CanHeadOfDelegationRespond(MeetingActionItem actionItem, IEnumerable<NationViewModel> includedNations, IEnumerable<NationViewModel> excludedNations)
        {
            var canRespond = default(bool);
            if (IsHeadOfDelegation && actionItem.Deadline >= DateTime.Now)
            {
                if (IsEligibleForResponding(actionItem, includedNations, excludedNations))
                {
                    canRespond = true;
                }
            }
            return canRespond;
        }

        /// <summary>
        /// Figures out if the Head of Delegation is eligible to respond to the given Action Item. This is completed by looking to see whether
        /// the HoD is included under "All Nations and SCs", or is in the Included Actionees list. Though, if the HoD is in the Excluded Nations
        /// list then no Eligibility can be sort.
        /// </summary>
        /// <returns>True if </returns>
        private bool IsEligibleForResponding(MeetingActionItem actionItem, IEnumerable<NationViewModel> includedNations, IEnumerable<NationViewModel> excludedNations)
        {
            var IsEligibleForResponding = default(bool);
            if (actionItem.All)
            {
                IsEligibleForResponding = true;
            }
            else
            {
                foreach (var nation in includedNations)
                {
                    if (nation.Id == Nation.Id)
                    {
                        IsEligibleForResponding = true;
                    }
                }
            }
            foreach (var nation in excludedNations)
            {
                if (nation.Id == Nation.Id)
                {
                    IsEligibleForResponding = false;
                }
            }
            return IsEligibleForResponding;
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
                    nationsViewModel.Add(new NationViewModel { Abbreviation = nation.DocumentOwner.Abbreviation, Id = nation.Id });
                }
            }
            return nationsViewModel;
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
        /// For switching views based on a given meeting, only show meetings since a given time.
        /// </summary>
        /// <param name="minimumMeetingDate">Any date after the period given.</param>
        /// <returns>A Select List for displaying in Razor drop down views.</returns>
        private SelectList GetMeetingsSinceGivenTime(DateTime minimumMeetingDate)
        {
            var meetings = new SelectList(GetRepository<Meeting>()
                .Get()
                .Where(m => m.Start > minimumMeetingDate)
                .OrderByDescending(m => m.Number), "Id", "Number");
            return meetings;
        }

        /// <summary>
        /// Return information relating to the user that is currently logged in.
        /// </summary>
        /// <returns><see cref="SystemUser"/> information about the current logged in user.</returns>
        private SystemUser GetCurrentLogedInUser()
        {
            var currentUser = SystemUser
                .GetCurrentUser(MembershipService, ProfileService, GetRepository<User>(), GetRepository<Account>());
            return currentUser;
        }
    }
}
