using System;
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
    public class RequireUserInGroupAttribute : AuthorizeAttribute
    {
        private int m_id;
        private readonly string m_idProperty;
        private readonly UnitOfWork m_unitOfWork;
        private readonly SystemUser m_currentUser;
        private readonly GroupSource m_groupSource;

        public RequireUserInGroupAttribute(int id, GroupSource groupSource = GroupSource.Id)
        {
            m_id = id;
            m_groupSource = groupSource;
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            m_unitOfWork = kernel.Get<UnitOfWork>();
            m_currentUser = SystemUser.GetCurrentUser(
                    kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());
        }

        public RequireUserInGroupAttribute(string idProperty, GroupSource groupSource = GroupSource.Id)
        {
            m_idProperty = idProperty;
            m_groupSource = groupSource;
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            m_unitOfWork = kernel.Get<UnitOfWork>();
            m_currentUser = SystemUser.GetCurrentUser(
                    kernel.Get<IMembershipService>(), kernel.Get<IProfileService>(), kernel.Get<UnitOfWork>());
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            UpdateIdValue(filterContext);

            var groupIdResolver = GroupIdResolverFactory.GetGroupSource(m_groupSource);
            var groupId = groupIdResolver.GetGroupId(m_id);

            var requiredGroup = m_unitOfWork.GetRepository<Group>().Get(groupId);
            
            if (!m_currentUser.IsActiveInGroup(requiredGroup))
            {
                var errorAlert = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You are not a member of the required group."
                };

                filterContext.Result = errorAlert.ErrorViewResult;
            }
        }

        private void UpdateIdValue(ControllerContext context)
        {
            if (m_idProperty != null)
            {
                m_id = Convert.ToInt32(context.Controller.ValueProvider.GetValue(m_idProperty).AttemptedValue);
            }
        }
    }
}