using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// View model responsible for updating a <see cref="AccountAdditionalRole"/>
    /// with a single <see cref="User"/>.
    /// </summary>
    public class UpdateAdditionalRoleSingleUserViewModel
    {
        /// <summary>
        /// Gets or sets the available <see cref="User"/> entities.
        /// </summary>
        [Display(Name = "User")]
        public SelectList AvailableUsers { get; set; }

        /// <summary>
        /// Gets or sets the selected Id of the <see cref="User"/>.
        /// </summary>
        public int? SelectedUserId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/> that the
        /// <see cref="AccountAdditionalRole"/> is associated to.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AdditionalRole"/> that is being modified.
        /// </summary>
        public AdditionalRole Role { get; set; }
    }
}