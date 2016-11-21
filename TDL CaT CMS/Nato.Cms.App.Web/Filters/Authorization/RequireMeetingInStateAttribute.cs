using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Enforces that a <see cref="Meeting"/> is in the requested state.
    /// </summary>
    public class RequireMeetingInStateAttribute : BaseAuthorizeAttribute
    {
        /// <summary>
        /// The <see cref="Meeting"/> statuses that have been requested.
        /// </summary>
        private IEnumerable<MeetingStatus> _meetingStatuses = new List<MeetingStatus>();

        /// <summary>
        /// The string representation of the Id property for the <see cref="Meeting"/> id.
        /// </summary>
        private string _idProperty;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequireMeetingInStateAttribute"/> class.
        /// </summary>
        /// <param name="idProperty">The name of the property which holds the ID of the object to get the required <see cref="Meeting"/> from.</param>
        /// <param name="meetingStatuses">The <see cref="MeetingStatus"/> entites that are considered valid states.</param>
        public RequireMeetingInStateAttribute(string idProperty, params MeetingStatus[] meetingStatuses)
        {
            _meetingStatuses = meetingStatuses;
            _idProperty = idProperty;
        }

        /// <summary>
        /// On authorization, make sure that the <see cref="Meeting"/> is in the requested states.
        /// </summary>
        /// <param name="filterContext">The filter context to use for validation.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var logger = kernel.Get<ILogger>();
            var meetingId = FetchIdValue(filterContext, _idProperty);

            try
            {
                var meeting = unitOfWork.GetRepository<Meeting>().Get(meetingId);

                if (_meetingStatuses.Contains(meeting.Status) == false)
                {
                    var user = unitOfWork.GetRepository<User>().GetByUsername(filterContext.HttpContext.User.Identity.Name);
                    var errorMessage = $@"
                        User '{user.FullName}' with an Id of '{user.Id}' cannot access meeting with an Id of '{meeting.Id}'. 
                        Meeting is not in the requested state. Meeting state: {meeting.Status}. Requested state(s): {GetMeetingStates()}";

                    LogError(logger, filterContext, errorMessage);
                }
            }
            catch (EntityNotFoundException exception)
            {
                LogError(logger, filterContext, exception.Message);
            }
        }

        /// <summary>
        /// Retrieve a readable sentance of the requested <see cref="MeetingStatus"/>.
        /// </summary>
        /// <returns>A readable sentance of the requested <see cref="MeetingStatus"/>.</returns>
        private string GetMeetingStates()
        {
            return _meetingStatuses.Any() ? $"{string.Join(",", _meetingStatuses)}." : "None.";
        }

        /// <summary>
        /// Log an error.
        /// </summary>
        /// <param name="logger">Logger to log messages with.</param>
        /// <param name="filterContext">The authorization context.</param>
        /// <param name="message">Message to log.</param>
        private void LogError(ILogger logger, AuthorizationContext filterContext, string message)
        {
            logger.Fatal(message);
            filterContext.Result = GetAccessDeniedResult();
            filterContext.HttpContext.Response.StatusCode = 403;
        }
    }
}