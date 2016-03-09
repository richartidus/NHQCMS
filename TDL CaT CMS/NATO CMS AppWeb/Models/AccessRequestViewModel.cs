using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for users that are requesting access.
    /// </summary>
    public class AccessRequestViewModel : IAccessRequest
    {
        #region Properties

        /// <summary>
        /// All nations that are a part of NATO.
        /// Used in JavaScript to filter Nationality select lists.
        /// </summary>
        public IEnumerable<Nation> NatoNations { get; set; }

        /// <summary>
        /// The ID of the group the user is requesting an account in.
        /// </summary>
        [DisplayName("Group")]
        public int? GroupId { get; set; }

        /// <summary>
        /// The role the user has requested in the group.
        /// </summary>
        [DisplayName("User Type")]
        public Role? UserType { get; set; }

        /// <summary>
        /// The status the user belongs to.
        /// </summary>
        [Required]
        [DisplayName("Working Entity")]
        public User.Statuses? Status { get; set; }

        /// <summary>
        /// The users sub-status within their status (e.g. Military, Civilian).
        /// </summary>
        [DisplayName("Mil/Civ")]
        public User.SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// The users NATO Rank.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Rank")]
        public int? RankId { get; set; }

        /// <summary>
        /// The users title.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Title")]
        public int? TitleId { get; set; }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// The ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// The organisation / company the user belongs to.
        /// </summary>
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Organisation / Company")]
        public string Organisation { get; set; }

        /// <summary>
        /// The users job or position within their organisation.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Position / Job Title")]
        public string Position { get; set; }

        /// <summary>
        /// The users email address.
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        /// <summary>
        /// An additional email address for the user.
        /// </summary>
        [EmailAddress]
        [MaxLength(255)]
        [DisplayName("Additional Email")]
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// The users NATO / National Communications Network number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.ALPHA_NUMERIC_HYPHEN_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "NATO / National Communications Network can only contain numbers, letters, hyphens and spaces.")]
        [DisplayName("NATO / National Communications Network")]
        public string NsnDsn { get; set; }

        /// <summary>
        /// The users phone number.
        /// </summary>
        [Required]
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Phone number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
        public string Phone { get; set; }

        /// <summary>
        /// The users Fax number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Fax number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
        public string Fax { get; set; }

        /// <summary>
        /// The 1st line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 1")]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// The 2nd line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 2")]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// The 3rd line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 3")]
        public string AddressLine3 { get; set; }

        /// <summary>
        /// The city the users address is in.
        /// </summary>
        [Required]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        public string City { get; set; }

        /// <summary>
        /// The state/county of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        public string State { get; set; }

        /// <summary>
        /// The ZIP/Post code of the users address.
        /// </summary>
        [Required]
        [DataType(DataType.PostalCode)]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("ZIP Code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// The country of the users address.
        /// </summary>
        [Required]
        [DisplayName("Country")]
        public int CountryId { get; set; }

        /// <summary>
        /// ID of the NATO organisation the user belongs to.
        /// </summary>
        [DisplayName("NATO Organisation")]
        public int? OrganisationId { get; set; }

        /// <summary>
        /// ID of the associated body the user is associated with.
        /// </summary>
        [DisplayName("Associated Body")]
        public int? AssociatedBodyId { get; set; }

        /// <summary>
        /// The reason the user is requesting access.
        /// </summary>
        [Required]
        [DisplayName("Reason for Request")]
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the military service the user has selected
        /// </summary>
        [DisplayName("Military Service")]
        public int? MilitaryServiceId { get; set; }

        #endregion

        #region SelectLists

        /// <summary>
        /// List of groups for group drop-down.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// List of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }

        /// <summary>
        /// List of NATO ranks for the rank drop-down.
        /// </summary>
        public SelectList Ranks { get; set; }

        /// <summary>
        /// List of titles for the title drop-down.
        /// </summary>
        public SelectList Titles { get; set; }

        /// <summary>
        /// List of nations for nationality drop-down.
        /// </summary>
        public SelectList Nations { get; set; }

        /// <summary>
        /// List of organisations for the organisation drop-down.
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// List of support staff for the support staff drop-down.
        /// </summary>
        public SelectList SupportStaffs { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MilitaryService"/> entities for the Military Services drop-down.
        /// </summary>
        public SelectList MilitaryServices { get; set; }

        #endregion
    }
}
