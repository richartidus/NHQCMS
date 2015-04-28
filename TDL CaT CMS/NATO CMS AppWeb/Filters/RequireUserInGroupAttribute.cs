using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute to make sure the current user is within the passed group id.
    /// </summary>
    public class RequireUserInGroupAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// The name of the property containing the database ID of the group the user needs to be in.
        /// </summary>
        public string GroupIdProperty { get; set; }

        public int? IdProperty { get; set; }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="groupIdProperty">The name of the property containing the ID of the group the user needs to be in.</param>
        public RequireUserInGroupAttribute(string groupIdProperty)
        {
            GroupIdProperty = groupIdProperty;
        }

        public RequireUserInGroupAttribute(int id)
        {
            IdProperty = id;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            try
            {
                var groupId = IdProperty ??
                              Convert.ToInt32(
                                  filterContext.Controller.ValueProvider.GetValue(GroupIdProperty).AttemptedValue);

                var kernel = NinjectHelper.GetDbResolverWithTransientScope();
                var groupRepository = kernel.Get<GenericRepository<Cms.Models.Domain.Group>>();

                var currentUser = SystemUser.GetCurrentUser(
                    kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());

                var group = groupRepository.Get(groupId);

                if (!currentUser.IsActiveInGroup(group))
                {
                    var errorAlert = new ErrorAlertView
                    {
                        Title = "Access Denied",
                        Message = "You are not a member of the required group."
                    };

                    filterContext.Result = errorAlert.ErrorViewResult;
                }
            }
            catch (EntityNotFoundException)
            {
                filterContext.Result = new HttpNotFoundResult("Requested group does not exist.");
            }
        }
    }
}