using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequireGroupPermissionFilter : AuthorizeAttribute
    {
        private readonly UnitOfWork m_unitOfWork;
        private readonly IMembershipService m_membershipService;
        private readonly IProfileService m_profileService;

        private readonly Permission m_requiredPermission;

        public RequireGroupPermissionFilter(UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService, Permission requiredPermission)
        {
            m_unitOfWork = unitOfWork;
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_requiredPermission = requiredPermission;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            base.OnAuthorization(filterContext);

            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_unitOfWork);
        }
    }
}