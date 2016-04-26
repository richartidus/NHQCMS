using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model displaying details of a <see cref="User"/>.
    /// </summary>
    public class UserDetailsViewModel : CommonUserViewModelProperties
    {
        /// <summary>
        /// Gets or sets the ID of the user within the CMS database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the users rank or title.
        /// </summary>
        [Required]
        public int RankTitleId { get; set; }

        /// <summary>
        /// Gets or sets the rank/title of the user as a string. Used for views.
        /// </summary>
        [DisplayName("Rank / Title")]
        public string RankTitle { get; set; }

        /// <summary>
        /// Gets or sets the nationality of the user as a string. Used for views.
        /// </summary>
        public string Nationality { get; set; }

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
        public SelectList Nations { get; set; }

        /// <summary>
        /// Gets or sets the list of organisations for the organisation drop-down.
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// Gets or sets the list of support staff for the support staff drop-down.
        /// </summary>
        public SelectList SupportStaffs { get; set; }

        /// <summary>
        /// Gets or sets the list of active accounts that the user has.
        /// </summary>
        public List<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user this object represents is the same as the logged in user.
        /// </summary>
        public bool IsCurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the military service the user is identified by.
        /// </summary>
        public MilitaryService MilitaryService { get; set; }

        /// <summary>
        /// Gets or sets the selected military service that the user is identified by.
        /// </summary>
        [Display(Name = "Military Service")]
        public int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MilitaryService"/> entities that the user can choose from.
        /// </summary>
        public SelectList MilitaryServices { get; set; }
    }
}
