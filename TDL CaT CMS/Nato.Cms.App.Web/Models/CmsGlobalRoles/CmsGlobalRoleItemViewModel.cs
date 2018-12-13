using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.CmsGlobalRoles
{
    /// <summary>
    /// View model for viewing the Cms Global Roles.
    /// </summary>
    public class CmsGlobalRoleItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CmsGlobalRoleItemViewModel"/> class.
        /// </summary>
        /// <param name="globalRole">The global role to build the view model with.</param>
        public CmsGlobalRoleItemViewModel(CmsGlobalRole globalRole)
        {
            if (globalRole == null)
            {
                throw new ArgumentNullException(nameof(globalRole), "Cannot be null");
            }

            Name = globalRole.User.DisplayName;
            Role = EnumHelper.GetValueDisplayName<GlobalRole>(globalRole.Role);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CmsGlobalRoleItemViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public CmsGlobalRoleItemViewModel()
        {
        }

        /// <summary>
        /// Gets the name of the user that the role is assigned to.
        /// </summary>
        [Display(Name = "Role Holder")]
        public string Name { get; private set; }

        /// <summary>
        /// Gets the role assigned to the user.
        /// </summary>
        [Display(Name = "Global Role")]
        public string Role { get; private set; }
    }
}