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
    public class RequireUserInGroupWithRoleFromConfigurationItemEditionAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the Configuration Item containg the group the user needs to be in.
        /// </summary>
        public string ConfigurationItemEditionIdProperty { get; set; }

        /// <summary>
        /// The role the user needs to have in the group.
        /// </summary>
        public Account.Roles Role { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="configurationItemEditionIdProperty">The name of the property containing the ID of the configuration item edition the user needs permission to access.</param>
        /// <param name="role">The role the user requires.</param>
        public RequireUserInGroupWithRoleFromConfigurationItemEditionAttribute(string configurationItemEditionIdProperty, Account.Roles role)
        {
            ConfigurationItemEditionIdProperty = configurationItemEditionIdProperty;
            Role = role;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var configurationItemEditionId = Convert.ToInt32(filterContext.Controller.ValueProvider.GetValue(ConfigurationItemEditionIdProperty).AttemptedValue);

            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var configurationItemEditionRepository = kernel.Get<IConfigurationItemEditionRepository>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<IUserRepository>(), kernel.Get<IAccountRepository>());
            var configurationItemEdition = configurationItemEditionRepository.Get(configurationItemEditionId);
            
            if(!currentUser.IsActiveInGroupWithRole(configurationItemEdition.ConfigurationItem.Group, Role))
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