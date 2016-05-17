using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Properties used by all <see cref="User"/> view models.
    /// </summary>
    public abstract class CommonUserViewModelProperties
    {
        /// <summary>
        /// Gets or sets the status the user belongs to.
        /// </summary>
        [Required]
        [DisplayName("Working Entity")]
        public Statuses? Status { get; set; }

        /// <summary>
        /// Gets or sets the users sub-status within their status (e.g. Military, Civilian).
        /// </summary>
        [DisplayName("Mil / Civ")]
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
        /// Gets or sets an additional email address for the user.
        /// </summary>
        [EmailAddress]
        [MaxLength(255)]
        [DisplayName("Additional Email")]
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// Gets or sets the users NATO / National Communications Network number.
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
            ErrorMessage = "Phone number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the users Fax number.
        /// </summary>
        [MaxLength(User.PHONE_MAX_LENGTH)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Fax number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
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
        /// Gets or sets the list of nations for country drop-down.
        /// </summary>
        public SelectList Countries { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MilitaryService"/> entities for the Military Services drop-down.
        /// </summary>
        public SelectList MilitaryServices { get; set; }

        /// <summary>
        /// Gets or sets the selected military service that the user is identified by.
        /// </summary>
        [DisplayName("Military Service")]
        public int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the list of NATO ranks for the rank drop-down.
        /// </summary>
        public SelectList Ranks { get; set; }

        /// <summary>
        /// Gets or sets the list of titles for the title drop-down.
        /// </summary>
        public SelectList Titles { get; set; }
    }
}