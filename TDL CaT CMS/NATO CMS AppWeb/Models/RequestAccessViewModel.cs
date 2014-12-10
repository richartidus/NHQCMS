using Nato.Cms.Common;
using Nato.Cms.Models.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for users that are requesting access.
    /// </summary>
    public class RequestAccessViewModel
    {
        /// <summary>
        /// The ID of the group the user is requesting an account in.
        /// </summary>
        [Required]
        [DisplayName("Group")]
        public int GroupId { get; set; }

        /// <summary>
        /// The role the user has requested in the group.
        /// </summary>
        [Required]
        [DisplayName("User Type")]
        public Account.Roles UserType { get; set; }

        /// <summary>
        /// The status the user belongs to.
        /// Nullable so the dropdown defaults to a blank option.
        /// </summary>
        [Required]
        public User.Statuses? Status { get; set; }

        /// <summary>
        /// The users substatus within their status (e.g. Military, Civilian).
        /// </summary>
        public User.SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// The users NATO Rank.
        /// Only used for views, controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Rank")]
        public int? RankId { get; set; }

        /// <summary>
        /// The users title.
        /// Only used for views, controllers need to bind this to the RankTitleId property.
        /// </summary>
        [DisplayName("Title")]
        public int? TitleId { get; set; }

        /// <summary>
        /// The Id of the users rank or title.
        /// </summary>
        [Required]
        public int RankTitleId { get; set; }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_SPACE_HYPHEN_REGULAR_EXPRESSION, ErrorMessage = "Last name can only have alphabetical characters, hyphens and spaces.")]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_SPACE_HYPHEN_REGULAR_EXPRESSION, ErrorMessage = "First name can only have alphabetical characters, hyphens and spaces.")]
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
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Organisation / Company can only have alphabetical characters, numbers, hyphens, spaces and periods.")]
        [DisplayName("Organisation / Company")]
        public string Organisation { get; set; }

        /// <summary>
        /// The users job or position within their organisation.
        /// </summary>
        [Required]
        [MaxLength(User.NAME_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Position / Job Title can only have alphabetical characters, numbers, hyphens and spaces.")]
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
        /// The users NSN or DSN number.
        /// </summary>
        [MaxLength(User.NSN_MAX_LENGTH)]
        [RegularExpression(CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION, ErrorMessage = "NATO / National Communications Network can only contain numbers and spaces.")]
        [DisplayName("NATO / National Communications Network")]
        public string NsnDsn { get; set; }

        /// <summary>
        /// The users phone number.
        /// </summary>
        [Required]
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(User.VALID_PHONE_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Phone numbers should be in an international format, excluding the + symbol.")]
        public string Phone { get; set; }

        /// <summary>
        /// The users Fax number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(User.VALID_PHONE_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Fax numbers should be in an international format, excluding the + symbol.")]
        public string Fax { get; set; }

        /// <summary>
        /// Any additional information about the users address.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Addtional Address Information can only contain letters, numbers and spaces.")]
        [DisplayName("Additional Address Information")]
        public string AdditionalAddressInfo { get; set; }

        /// <summary>
        /// The users house number.
        /// </summary>
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPACE_REGULAR_EXPRESSION, ErrorMessage = "House Number can only contain numbers, letters and spaces.")]
        [DisplayName("House Number")]
        public string HouseNo { get; set; }

        /// <summary>
        /// The street address of the user.
        /// </summary>
        [Required]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "Street can only contain numbers, letters, hyphens and spaces.")]
        public string Street { get; set; }

        /// <summary>
        /// The city the users address is in.
        /// </summary>
        [Required]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "City can only contain letters and spaces.")]
        public string City { get; set; }

        /// <summary>
        /// The state/county of the users address.
        /// </summary>
        [Required]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_SPACE_REGULAR_EXPRESSION, ErrorMessage = "State can only contain letters and spaces.")]
        public string State { get; set; }

        /// <summary>
        /// The ZIP/Post code of the users address.
        /// </summary>
        [Required]
        [DataType(DataType.PostalCode)]
        [MaxLength(User.ADDRESS_MAX_LENGTH)]
        [RegularExpression(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION, ErrorMessage = "ZIP Code can only contain letters, numbers, hyphens and spaces.")]
        [DisplayName("ZIP Code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// The country of the users address.
        /// </summary>
        [Required]
        [DisplayName("Country")]
        public int CountryId { get; set; }


        /// <summary>
        /// List of groups for group dropdown.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// List of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }

        /// <summary>
        /// List of NATO ranks for the rank dropdown.
        /// </summary>
        public SelectList Ranks { get; set; }

        /// <summary>
        /// List of titles for the title dropdown.
        /// </summary>
        public SelectList Titles { get; set; }

        /// <summary>
        /// List of nations for nationality dropdown.
        /// </summary>
        public SelectList Nations { get; set; }
    }
}