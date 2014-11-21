using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute to make sure the current user is within the passed group id.
    /// </summary>
    public class RequireUserInGroupAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The database ID of the group the user needs to be in.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="groupId">The ID of the group the user needs to be in.</param>
        public RequireUserInGroupAttribute(int groupId)
        {
            GroupId = groupId;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var groupRepository = kernel.Get<IGroupRepository>();

            var currentUser = SystemUser.GetCurrentUser(kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<IUserRepository>(), kernel.Get<IAccountRepository>());

            var group = groupRepository.Get(GroupId);
            
            if(!currentUser.IsActiveInGroup(group))
            {
                filterContext.Result = new ViewResult { ViewName = @"~\Views\Shared\AccessDenied.cshtml" };
            }
        }
    }
}