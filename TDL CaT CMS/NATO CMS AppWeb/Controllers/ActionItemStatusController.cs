using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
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
        public ActionResult Index(ActionItemStatusViewModel viewModel)
        {
            var actionItemResponseViewModel = new List<MeetingActionItemStatusListViewModel>();

            var currentUser = SystemUser
                .GetCurrentUser(MembershipService, ProfileService, GetRepository<User>(), GetRepository<Account>());

            var group = GetRepository<Meeting>()
                .Get(m => m.Id == viewModel.MeetingId)
                .Select(m => m.Group)
                .FirstOrDefault();

            if (currentUser.UserHasRoleInGroup(Account.Roles.HeadOfDelegation, group))
            {
                IsHeadOfDelegation = true;
                Nation = currentUser.CmsUser.Nationality;
            }

            return View();
        }


	}
}