using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Filters
{
    public class EnforceManageMeetingReleasability : AuthorizeAttribute
    {
        /// <summary>
        /// The Meeting Id, used to get the Releasability for a meeting.
        /// </summary>
        string MeetingId { get; set; }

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
        /// If the Agenda had a releasability, and the user is not in that releasability, then the method sets the 
        /// contexts result to the error alert.
        /// </summary>
        /// <param name="filterContext">The action that is currently executing.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var repository = kernel.Get<UnitOfWork>();
            var user = SystemUser
                .GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), repository);

            var meetingId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(MeetingId).AttemptedValue);
            repository.GetRepository<AgendaReleasability>()
                .Get(ar => ar.Meeting.Id == meetingId)
                .ToList()
                .ForEach(ar =>
                {
                    var theReleasability = repository.GetRepository<Releasability>().Get().FirstOrDefault(r => r.Id == ar.Releasability.Id);
                    if (!user.Nationality.IsInReleasability(theReleasability))
                    {
                        var errorAlert = new ErrorAlertView
                        {
                            Title = "You do not have permission to access this document.",
                            Message = "You cannot access this document.",
                            Description = "Access has been restricted based on your account information."
                        };
                        filterContext.Result = errorAlert.ErrorViewResult;
                    }
                });

        }
    }
}