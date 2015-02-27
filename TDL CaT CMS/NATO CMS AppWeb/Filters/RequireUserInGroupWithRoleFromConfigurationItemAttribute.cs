using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ninject;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters
{
    public class RequireUserInGroupWithRoleFromConfigurationItemAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the Configuration Item containg the group the user needs to be in.
        /// </summary>
        public string ConfigurationItemIdProperty { get; set; }

        /// <summary>
        /// The role the user needs to have in the group.
        /// </summary>
        public Account.Roles Role { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="configurationItemIdProperty">The name of the property containing the ID of the group the user needs to be in.</param>
        /// <param name="role">The role the user requires.</param>
        public RequireUserInGroupWithRoleFromConfigurationItemAttribute(string configurationItemIdProperty, Account.Roles role)
        {
            ConfigurationItemIdProperty = configurationItemIdProperty;
            Role = role;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var configurationItemId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(ConfigurationItemIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var configurationItemRepository = kernel.Get<IConfigurationItemRepository>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<IUserRepository>(), kernel.Get<IAccountRepository>());
            var configurationItem = configurationItemRepository.Get(configurationItemId);
            
            if(!currentUser.IsActiveInGroupWithRole(configurationItem.Group, Role))
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You are not a member of the required group or do not have the correct role."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }
    }
}