using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ninject;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute to make sure the current user is within the passed group id with the passed role from a Meeting object.
    /// </summary>
    public class RequireUserInEitherGroupWithRoleFromMeetingAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the group the user needs to be in.
        /// </summary>
        public string MeetingIdProperty { get; set; }

        /// <summary>
        /// A required role within the group the user needs.
        /// </summary>
        public Account.Roles FirstRole { get; set; }

        /// <summary>
        /// A required role within the group the user needs.
        /// </summary>
        public Account.Roles SecondRole { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="meetingIdProperty">The name of the property containing the ID of the meeting containing the group.</param>
        /// <param name="role">The role the user needs to access the page.</param>
        public RequireUserInEitherGroupWithRoleFromMeetingAttribute(string meetingIdProperty, Account.Roles firstRole, Account.Roles secondRole)
        {
            MeetingIdProperty = meetingIdProperty;
            FirstRole = firstRole;
            SecondRole = secondRole;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var meetingId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(MeetingIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var groupRepository = kernel.Get<GenericRepository<Group>>();
            var meetingRepository = kernel.Get<GenericRepository<Meeting>>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<GenericRepository<User>>(), kernel.Get<GenericRepository<Account>>());
            var meeting = meetingRepository.Get(meetingId);

            var group = groupRepository.Get(meeting.Group.Id);

            var isAuthorized = default(bool);

            if (currentUser.IsActiveInGroupWithRole(group, FirstRole) || currentUser.IsActiveInGroupWithRole(group, SecondRole))
            {
                isAuthorized = true;
            }

            if (!isAuthorized)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have the required role in the group."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}