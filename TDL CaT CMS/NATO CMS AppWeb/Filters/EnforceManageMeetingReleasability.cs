using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    public class EnforceManageMeetingReleasability : AuthorizeAttribute
    {
        /// <summary>
        /// In order to check the Releasability for a component relating to the Meeting Management, the Meeting is required.
        /// </summary>
        public EnforceManageMeetingReleasability(string meetingId)
        {
            if (string.IsNullOrEmpty(meetingId))
            {
                throw new NullReferenceException();
            }

            MeetingId = meetingId;
        }

        /// <summary>
        /// The Meeting Id, used to get the Releasability for a meeting.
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
            var repository = kernel.Get<UnitOfWork>();
            var user = SystemUser
                .GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), repository);

            var meetingId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(MeetingId).AttemptedValue);
            var agendaReleasability = repository.GetRepository<AgendaReleasability>()
                .Get(ar => ar.Meeting.Id == meetingId)
                .ToList();

            if (!agendaReleasability.Any())
            {
                var releasability = new Releasability("NATO")
                {
                    Communities = repository.GetRepository<Community>().Get(c => c.Abbreviation == "NATO").ToList()
                };
                CheckUserIsInReleasability(filterContext, user, releasability);
            }
            else
            {
                foreach (var ar in agendaReleasability)
                {
                    var releasability =
                        repository.GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == ar.Releasability.Id);
                    CheckUserIsInReleasability(filterContext, user, releasability);
                }

                ;
            }
        }

        /// <summary>
        /// Checks that the requested document is accessible to a given user.
        /// </summary>
        private void CheckUserIsInReleasability(
            AuthorizationContext filterContext, 
            SystemUser user, 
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
