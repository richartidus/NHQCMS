using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Ninject;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequireUserIsCurrentUserFromAccount : AuthorizeAttribute
    {

        /// <summary>
        /// The name of the property containing the database ID of the user the user needs to be.
        /// </summary>
        public string UserIdProperty { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="userIdProperty">The name of the property containing the ID of the group the user needs to be in.</param>
        public RequireUserIsCurrentUserFromAccount(string userIdProperty)
        {
            UserIdProperty = userIdProperty;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var accountId =
                Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(UserIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();


            var accountRepository = kernel.Get<UnitOfWork>().GetRepository<Account>();
            var account = accountRepository.Get(accountId);

            var currentUser = SystemUser.GetCurrentUser(
                kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());

            if (currentUser.CmsUser.Id != account.User.Id)
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have permission to view this page."
                };

                filterContext.Result = errorAlert.ErrorJsonResult;
            }
        }



    }
}