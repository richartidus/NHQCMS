using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Used to aid in the management of Cms-wide roles in the system
    /// </summary>
    public static class CmsGlobalRoleHelper
    {
        /// <summary>
        /// Return a boolean value as to whether a specific global role is allowed multiple users.
        /// </summary>
        /// <param name="Role">Role to determine whether multiple users can be added to the role</param>
        /// <returns>Boolean value as to whether multiple users can be added to the role</returns>
        public static bool IsAllowedMultipleUsers(CmsGlobalRole Role)
        {
            var isAllowed = false;
            switch(Role)
            {
                case CmsGlobalRole.iHubPublishing:
                    isAllowed = true;
                    break;
            }
            return isAllowed;
        }
    }
}