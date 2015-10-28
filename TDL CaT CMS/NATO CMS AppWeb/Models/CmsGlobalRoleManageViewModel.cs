using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for managing global roles throughout the system
    /// </summary>
    public class CmsGlobalRoleManageViewModel
    {
        /// <summary>
        /// List of Roles that are to be managed
        /// </summary>
        public List<CmsGlobalRoleViewModel> Roles { get; set; }
    }
}