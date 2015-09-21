using System.Web.Mvc;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public class RequirePermissionFilter : AuthorizeAttribute
    {
        private readonly Permission m_requiredPermission;

        public RequirePermissionFilter(Permission requiredPermission)
        {
            m_requiredPermission = requiredPermission;
        }
    }
}