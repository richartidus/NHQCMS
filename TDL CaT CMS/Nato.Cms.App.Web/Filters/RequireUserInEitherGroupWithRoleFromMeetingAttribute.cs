using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Ninject;
using Nato.Cms.Models.Domain.Extensions;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute to make sure the current user is within the passed group id with the passed role from a Meeting object.
    /// </summary>
    public class RequireUserInEitherGroupWithRoleFromMeetingAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="meetingIdProperty">The name of the property containing the ID of the meeting containing the group.</param>
        /// <param name="role">The role the user needs to access the page.</param>
        public RequireUserInEitherGroupWithRoleFromMeetingAttribute(
            string meetingIdProperty,
            Role firstRole,
            Role secondRole)
        {
            MeetingIdProperty = meetingIdProperty;
            FirstRole = firstRole;
            SecondRole = secondRole;
        }

        /// <summary>
        /// The name of the property containing the database ID of the group the user needs to be in.
        /// </summary>
        public string MeetingIdProperty { get; set; }

        /// <summary>
        /// A required role within the group the user needs.
        /// </summary>
        public Role FirstRole { get; set; }

        /// <summary>
        /// A required role within the group the user needs.
        /// </summary>
        public Role SecondRole { get; set; }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var meetingId =
                Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(MeetingIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var groupRepository = kernel.Get<GenericRepository<Group>>();
            var meetingRepository = kernel.Get<GenericRepository<Meeting>>();
            var unitOfWork = kernel.Get<UnitOfWork>();

            var currentUser = unitOfWork.GetRepository<User>()
                 .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            var meeting = meetingRepository.Get(meetingId);

            var group = groupRepository.Get(meeting.Group.Id);

            var isAuthorized = default(bool);

            if (group.IsActiveInGroupWithRole(currentUser, FirstRole) ||
                group.IsActiveInGroupWithRole(currentUser, SecondRole))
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
