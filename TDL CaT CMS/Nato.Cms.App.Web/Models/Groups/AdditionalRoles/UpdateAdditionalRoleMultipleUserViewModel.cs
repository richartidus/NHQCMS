using System.ComponentModel;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// View model responsible for updating a <see cref="AccountAdditionalRole"/>
    /// with multiple <see cref="User"/>.
    /// </summary>
    public class UpdateAdditionalRoleMultipleUserViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/> that the
        /// <see cref="AccountAdditionalRole"/> is associated to.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="AdditionalRole"/> that is being modified.
        /// </summary>
        public AdditionalRole Role { get; set; }

        /// <summary>
        /// Gets or sets the selected users for the <see cref="AdditionalRole"/>.
        /// </summary>
        [DisplayName("Included Users")]
        public PeoplePickerViewModel IncludedUsers { get; set; } = new PeoplePickerViewModel();
    }
}