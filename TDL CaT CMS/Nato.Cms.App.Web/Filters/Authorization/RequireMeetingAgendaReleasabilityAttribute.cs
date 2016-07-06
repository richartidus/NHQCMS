using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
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
        /// Initializes a new instance of the <see cref="RequireMeetingAgendaReleasabilityAttribute"/> class.
        /// </summary>
        /// <remarks>In order to check the <see cref="Releasability"/>, the Meeting identifier is required.</remarks>
        /// <param name="idProperty">The Meeting identifier to use.</param>
        public RequireMeetingAgendaReleasabilityAttribute(string idProperty)
        {
            if (string.IsNullOrEmpty(idProperty))
            {
                throw new NullReferenceException();
            }

            _idProperty = idProperty;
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

            // Fetch the Agenda Releasability for the meeting.
            var agendaReleasabilities = unitOfWork.GetRepository<AgendaReleasability>()
                .Get(agendaReleasability => agendaReleasability.Meeting.Id == meetingIdToResolve)
                .ToList();

            // No releasabilities for the agenda?
            if (agendaReleasabilities.Any() == false)
            {
                // Default to the NATO releasability.
                var releasability = new Releasability("NATO")
                {
                    Communities = unitOfWork.GetRepository<Community>().Get(community => community.Abbreviation == "NATO").ToList()
                };

                CheckUserIsInReleasability(filterContext, currentUser, releasability);
            }
            else
            {
                // Check the user's nationality matches all agenda releasabilities.
                foreach (var agendaReleasability in agendaReleasabilities)
                {
                    var releasability = unitOfWork.GetRepository<Releasability>()
                        .Get()
                        .FirstOrDefault(r => r.Id == agendaReleasability.Releasability.Id);

                    CheckUserIsInReleasability(filterContext, currentUser, releasability);
                }
            }
        }

        /// <summary>
        /// Checks that the requested document is accessible to a given user.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        /// <param name="user">The user to check.</param>
        /// <param name="releasability">The releasability to check.</param>
        private void CheckUserIsInReleasability(AuthorizationContext filterContext, User user, Releasability releasability)
        {
            if (user.Nationality.IsInReleasability(releasability) == false)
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
