using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Workflows.AccessRequests;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model used for users that are requesting access.
    /// </summary>
    public class AccessRequestViewModel : CommonUserViewModelProperties, IAccessRequestViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the group the user is requesting an account in.
        /// </summary>
        [DisplayName("Group")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the role the user has requested in the group.
        /// </summary>
        [DisplayName("User Type")]
        public AccountRole? UserType { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        [System.ComponentModel.DataAnnotations.Compare(nameof(Email), ErrorMessage = "Email addresses do not match.")]
        [Display(Name = "Confirm Email")]
        public string EmailConfirm { get; set; }

        /// <summary>
        /// Gets or sets the ID of the NATO organisation the user belongs to.
        /// </summary>
        [DisplayName("NATO Organisation")]
        public int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="OfficeSymbol"/> for the user.
        /// </summary>
        [DisplayName("Office Symbol")]
        public int? OfficeSymbolId { get; set; }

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
        /// Gets or sets the ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the delegation the user is representing.
        /// </summary>
        [Required]
        [DisplayName("Delegation")]
        public int DelegationId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MultinationalOrganisation"/> the user is requesting (if applicable).
        /// </summary>
        [DisplayName("Other NATO / Non-NATO Organisation")]
        public int? MultinationalOrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the list of groups for group drop-down.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// Gets or sets the list of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for nationality drop-down.
        /// </summary>
        /// <remarks>
        /// Not a SelectList because data attributes are used client-side.
        /// </remarks>
        public IEnumerable<DataSelectListItem> Nationalities { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for the Delegation drop-down.
        /// </summary>
        /// <remarks>
        /// Not a SelectList because data attributes are used client-side.
        /// </remarks>
        public IEnumerable<DataSelectListItem> Delegations { get; set; }

        /// <summary>
        /// Gets or sets the list of organisations for the organisation drop-down.
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// Gets or sets the list of support staff for the support staff drop-down.
        /// </summary>
        public SelectList SupportStaffs { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="OfficeSymbol"/> for the Office Symbol drop-down.
        /// </summary>
        public IEnumerable<DataSelectListItem> OfficeSymbols { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MultinationalOrganisation"/> for the drop-down.
        /// </summary>
        public SelectList MultinationalOrganisations { get; set; }
    }
}
