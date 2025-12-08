using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorization attribute that requires a meeting is required to check the Releasability for a component
    /// within the Meeting Management.
    /// /// </summary>
    public class RequireMeetingAgendaReleasabilityAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The name of the property which holds the ID to resolve the <see cref="Meeting"/> from.
        /// </summary>
        private readonly string _idProperty;

        /// <summary>
        /// The source object to resolve the <see cref="Meeting"/> ID from.
        /// </summary>
        private readonly ResolverIdSource _meetingIdSource;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireMeetingAgendaReleasabilityAttribute"/> class.
        /// </summary>
        /// <remarks>In order to check the <see cref="Releasability"/>, the Meeting identifier is required.</remarks>
        /// <param name="meetingIdSource">The source to resolve the <see cref="Meeting"/> ID from.</param>
        /// <param name="idProperty">The Meeting identifier to use.</param>
        public RequireMeetingAgendaReleasabilityAttribute(string idProperty, ResolverIdSource meetingIdSource)
        {
            if (string.IsNullOrEmpty(idProperty))
            {
                throw new NullReferenceException();
            }

            _idProperty = idProperty;
            _meetingIdSource = meetingIdSource;
        }

        /// <summary>
        /// If the Agenda had a releasability, and the user is not in that releasability, then the method sets the
        /// contexts result to the error alert.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();

            // Get the current user.
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            // Fetch the Meeting identifier to resolve.
            var meetingIdToResolve = FetchIdValue(filterContext, _idProperty);

            // Fetch the meeting.
            var meeting = default(Meeting);
            switch (_meetingIdSource)
            {
                case ResolverIdSource.MeetingId:
                    meeting = unitOfWork.GetRepository<Meeting>().Get(meetingIdToResolve);
                    break;
                case ResolverIdSource.RecordId:
                    meeting = unitOfWork.GetRepository<Record>().Get(meetingIdToResolve).Meeting;
                    break;
                case ResolverIdSource.BaseReferenceId:
                    meeting = unitOfWork.GetRepository<BaseReference>().Get(meetingIdToResolve).Meeting;
                    break;
                default:
                    throw new NotImplementedException($"{_meetingIdSource} has not been implemented.");
            }

            // Check the releasability for the meeting.
            CheckUserIsInReleasability(filterContext, currentUser, meeting.Releasability);
        }

        /// <summary>
        /// Checks that the requested document is accessible to a given user.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        /// <param name="user">The user to check.</param>
        /// <param name="releasability">The releasability to check.</param>
        private void CheckUserIsInReleasability(AuthorizationContext filterContext, User user, Releasability releasability)
        {
            if (user.TryGetDefaultDelegation() == null || user.TryGetDefaultDelegation().IsInReleasability(releasability) == false)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "You do not have permission to access this document.",
                    Message = "You cannot access this document.",
                    Description = "Access has been restricted based on your account information."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}
