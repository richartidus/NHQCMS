using Nato.Cms.App.Web.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Ninject;

using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.MembershipService;

namespace Nato.Cms.App.Web.Filters
{
    public class RequireUserIsCurrentAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the user the user needs to be.
        /// </summary>
        public string UserIdProperty { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="userIdProperty">The name of the property containing the ID of the group the user needs to be in.</param>
        public RequireUserIsCurrentAttribute(string userIdProperty)
        {
            UserIdProperty = userIdProperty;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var userId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(UserIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var groupRepository = kernel.Get<GenericRepository<Cms.Models.Domain.Group>>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<GenericRepository<Cms.Models.Domain.User>>(), kernel.Get<GenericRepository<Cms.Models.Domain.Account>>());
            
            if(currentUser.CmsUser.Id != userId)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have permission to view this page."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}