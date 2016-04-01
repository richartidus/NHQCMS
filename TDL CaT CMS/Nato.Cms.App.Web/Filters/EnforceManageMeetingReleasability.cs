using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Authorization attribute that requires a meeting is required to check the Releasability for a component
    /// within the Meeting Management.
    /// /// </summary>
    public class EnforceManageMeetingReleasability : AuthorizeAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnforceManageMeetingReleasability"/> class.
        /// </summary>
        /// <remarks>In order to check the Releasability for a component relating to the Meeting Management, the Meeting is required.</remarks>
        public EnforceManageMeetingReleasability(string meetingId)
        {
            if (string.IsNullOrEmpty(meetingId))
            {
                throw new NullReferenceException();
            }

            MeetingId = meetingId;
        }

        /// <summary>
        /// Gets or sets the Meeting Id, used to get the Releasability for a meeting.
        /// </summary>
        private string MeetingId { get; set; }

        /// <summary>
        /// If the Agenda had a releasability, and the user is not in that releasability, then the method sets the
        /// contexts result to the error alert.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var unitOfWork = kernel.Get<UnitOfWork>();
            var currentUser = unitOfWork.GetRepository<User>()
                .GetByUsername(filterContext.HttpContext.User.Identity.Name);

            var meetingId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(MeetingId).AttemptedValue);
            var agendaReleasability = unitOfWork.GetRepository<AgendaReleasability>()
                .Get(ar => ar.Meeting.Id == meetingId)
                .ToList();

            if (!agendaReleasability.Any())
            {
                var releasability = new Releasability("NATO")
                {
                    Communities = unitOfWork.GetRepository<Community>().Get(c => c.Abbreviation == "NATO").ToList()
                };
                CheckUserIsInReleasability(filterContext, currentUser, releasability);
            }
            else
            {
                foreach (var ar in agendaReleasability)
                {
                    var releasability =
                        unitOfWork.GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == ar.Releasability.Id);
                    CheckUserIsInReleasability(filterContext, currentUser, releasability);
                }
            }
        }

        /// <summary>
        /// Checks that the requested document is accessible to a given user.
        /// </summary>
        private void CheckUserIsInReleasability(
            AuthorizationContext filterContext,
            User user,
            Releasability releasability)
        {
            if (!user.Nationality.IsInReleasability(releasability))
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
