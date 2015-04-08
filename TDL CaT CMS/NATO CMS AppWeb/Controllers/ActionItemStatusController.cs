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
            : base (unitOfWork)
        {
            MembershipService = membershipService;
            ProfileService = profileService;
        }

        private IMembershipService MembershipService { get; set; }

        private IProfileService ProfileService { get; set; }

        private bool IsHeadOfDelegation { get; set; }

        private Nation Nation { get; set; }

        /// <summary>
        /// Given a particular meeting and HoD, return the outstanding Action Items.
        /// </summary>
        /// <param name="viewModel">The Meeting Id and HoD Id.</param>
        /// <returns>An ActionItemResponse view model.</returns>
        public ActionResult Index(int id)
        {
            var actionItemResponseViewModel = new List<MeetingActionItemStatusListViewModel>();
            var meetingsViewModel = new List<MeetingViewModel>();
            var allMeetingNumbersUsed = new List<int>();

            var minimumMeetingDate = new DateTime(2012, 1, 1);
            var meetings = new SelectList(GetRepository<Meeting>()
                .Get()
                .Where(m => m.Start > minimumMeetingDate)
                .OrderByDescending(m => m.Number), "Id", "Number");


            var currentUser = SystemUser
                .GetCurrentUser(MembershipService, ProfileService, GetRepository<User>(), GetRepository<Account>());

            var group = GetRepository<Meeting>()
                .Get(m => m.Id == id)
                .Select(m => m.Group)
                .FirstOrDefault();

            if (currentUser.UserHasRoleInGroup(Account.Roles.HeadOfDelegation, group))
            {
                IsHeadOfDelegation = true;
                Nation = currentUser.CmsUser.Nationality;
            }

            var actionItemsForMeeting = GetRepository<MeetingActionItem>().Get(mai => mai.MeetingId == id);
            

            foreach (var actionItem in actionItemsForMeeting)
            {
                
                var actionItemNations = GetRepository<ActionItemNations>().Get().Where(ain => ain.MeetingActionItemId == actionItem.Id);
                var allNationsAndScs = actionItem.All;
                var includedNations = new List<NationViewModel>();
                var excludedNations = new List<NationViewModel>();

                var isIncluded = actionItemNations.Where(ain => ain.IsIncluded == true);
                var isExcluded = actionItemNations.Where(ain => ain.IsIncluded == false);
                var isOnIncludedList = default(bool);
                var isOnExcludedList = default(bool);
                var canRespond = default(bool);

                if (isIncluded.Count() > uint.MinValue && allNationsAndScs == false)
                {
                    foreach (var included in isIncluded)
                    {
                        includedNations.Add(new NationViewModel
                        {
                            Abbreviation = included.DocumentOwner.Abbreviation,
                            Id = included.Id
                        });
                        if (IsHeadOfDelegation && Nation.Id == included.NationId)
                        {
                            isOnIncludedList = true;
                        }
                    }
                }
                else if (allNationsAndScs)
                {
                    isOnIncludedList = true;
                }

                if (isExcluded.Count() > uint.MinValue)
                {
                    foreach (var included in isExcluded)
                    {
                        excludedNations.Add(new NationViewModel
                        {
                            Abbreviation = included.DocumentOwner.Abbreviation,
                            Id = included.Id
                        });
                        if (IsHeadOfDelegation && Nation.Id == included.NationId)
                        {
                            isOnExcludedList = true;
                        }
                    }
                }

                
                if (IsHeadOfDelegation && actionItem.Deadline >= DateTime.Now && (!isOnExcludedList && (allNationsAndScs || isOnIncludedList)))
                {
                    canRespond = true;
                }

                var actionItemStatus = new MeetingActionItemStatusListViewModel
                {
                    ActionItemDescription = actionItem.Description,
                    ActionItemNumber = actionItem.ActionItem.ActionItemNumber,
                    CanRespond = canRespond,
                    Deadline = actionItem.Deadline.ToShortDateString(),
                    ExemptActionees = excludedNations,
                    IncludedActionees = includedNations,
                    MeetingNumber = actionItem.ActionItem.Meeting.Number,
                    SilenceProcedure = actionItem.SilenceProcedure,
                    NationsAndSCs = allNationsAndScs,
                };
                allMeetingNumbersUsed.Add(actionItem.ActionItem.Meeting.Number);
                actionItemResponseViewModel.Add(actionItemStatus);
            }
            var actionItemListViewModel = new ActionItemListViewModel
            {
                ActionItems = actionItemResponseViewModel.OrderByDescending(a => a.MeetingNumber),
                MeetingNumbers = allMeetingNumbersUsed.Distinct(),
                Meetings = meetings,
            };

            var currentMeeting = GetRepository<Meeting>().Get(m => m.Id == id).FirstOrDefault();
            if (currentMeeting != null)
            {
                var meetingNumber = currentMeeting.Number;
                var meetingGroup = currentMeeting.Group.Name;
                actionItemListViewModel.DocumentTitle = NumberOrdinal.Ordinal(meetingNumber) + " " + meetingGroup;
            }

            actionItemListViewModel.IsHeadOfDelegation = IsHeadOfDelegation;

            return View("Index", actionItemListViewModel);
        }


	}
}