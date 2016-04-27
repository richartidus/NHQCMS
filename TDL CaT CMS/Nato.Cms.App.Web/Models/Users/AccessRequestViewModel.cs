using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model used for users that are requesting access.
    /// </summary>
    public class AccessRequestViewModel : CommonUserViewModelProperties, IAccessRequest
    {
        /// <summary>
        /// Gets or sets all nations that are a part of NATO.
        /// Used in JavaScript to filter Nationality select lists.
        /// </summary>
        public IEnumerable<Nation> NatoNations { get; set; }

        /// <summary>
        /// Gets or sets the ID of the group the user is requesting an account in.
        /// </summary>
        [DisplayName("Group")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the role the user has requested in the group.
        /// </summary>
        [DisplayName("User Type")]
        public Role? UserType { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the ID of the NATO organisation the user belongs to.
        /// </summary>
        [DisplayName("NATO Organisation")]
        public int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the associated body the user is associated with.
        /// </summary>
        [DisplayName("Associated Body")]
        public int? AssociatedBodyId { get; set; }

        /// <summary>
        /// Gets or sets the reason the user is requesting access.
        /// </summary>
        [Required]
        [DisplayName("Reason for Request")]
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the military service the user has selected
        /// </summary>
        [DisplayName("Military Service")]
        public int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the list of groups for group drop-down.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// Gets or sets the list of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }

        /// <summary>
        /// Gets or sets the list of NATO ranks for the rank drop-down.
        /// </summary>
        public SelectList Ranks { get; set; }

        /// <summary>
        /// Gets or sets the list of titles for the title drop-down.
        /// </summary>
        public SelectList Titles { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for nationality drop-down.
        /// </summary>
        /// <remarks>
        /// Not a SelectList because data attributes are used client-side.
        /// </remarks>
        public IEnumerable<DataSelectListItem> Nationalities { get; set; }

        /// <summary>
        /// Gets or sets the list of organisations for the organisation drop-down.
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// Gets or sets the list of support staff for the support staff drop-down.
        /// </summary>
        public SelectList SupportStaffs { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MilitaryService"/> entities for the Military Services drop-down.
        /// </summary>
        public SelectList MilitaryServices { get; set; }
    }
}
