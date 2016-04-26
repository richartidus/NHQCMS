using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model representing a user.
    /// </summary>
    public class UserDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the user within the CMS database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the status the user belongs to.
        /// </summary>
        [Required]
        public User.Statuses? Status { get; set; }

        /// <summary>
        /// Gets or sets the users sub-status within their status (e.g. Military, Civilian).
        /// </summary>
        public User.SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the users NATO Rank.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Rank")]
        public int? RankId { get; set; }

        /// <summary>
        /// Gets or sets the users title.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Title")]
        public int? TitleId { get; set; }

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
        /// Gets or sets the last name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the organisation / company the user belongs to.
        /// </summary>
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Organisation / Company")]
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the users job or position within their organisation.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [DisplayName("Position / Job Title")]
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets an additional email address for the user.
        /// </summary>
        [EmailAddress]
        [MaxLength(255)]
        [DisplayName("Additional Email")]
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// Gets or sets the users NSN or DSN number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.ALPHA_NUMERIC_HYPHEN_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "NATO / National Communications Network can only contain numbers, letters, hyphens and spaces.")]
        [DisplayName("NATO / National Communications Network")]
        public string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the users phone number.
        /// </summary>
        [Required]
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Phone numbers should be in an international format, excluding the + symbol.")]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the users Fax number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Fax numbers should be in an international format, excluding the + symbol.")]
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the 1st line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 1")]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the 2nd line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 2")]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the 3rd line of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("Address Line 3")]
        public string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the city the users address is in.
        /// </summary>
        [Required]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the state/county of the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the ZIP/Post code of the users address.
        /// </summary>
        [Required]
        [DataType(DataType.PostalCode)]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [DisplayName("ZIP Code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets the country of the users address.
        /// </summary>
        [Required]
        [DisplayName("Country")]
        public int CountryId { get; set; }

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
