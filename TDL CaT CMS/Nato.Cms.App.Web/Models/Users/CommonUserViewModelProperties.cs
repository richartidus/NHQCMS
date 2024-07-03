using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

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
        public SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the users NATO Rank.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoRankTitle"/> property.
        /// </remarks>
        [DisplayName("Rank")]
        public int? RankId { get; set; }

        /// <summary>
        /// Gets or sets the users title.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoRankTitle"/> property.
        /// </remarks>
        [DisplayName("Title")]
        public int? TitleId { get; set; }

        /// <summary>
        /// Gets or sets the users NATO Grade.
        /// </summary>
        /// <remarks>
        /// Only used for views; controllers need to bind this to the <see cref="User.NatoGrade"/> property.
        /// </remarks>
        [DisplayName("NATO Grade")]
        public int? NatoGradeId { get; set; }

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NameMaxLength)]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        [Required]
        [MaxLength(User.NameMaxLength)]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the organisation / company the user belongs to.
        /// </summary>
        [MaxLength(User.NameMaxLength)]
        [DisplayName("Organisation / Company")]
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the users job or position within their organisation.
        /// </summary>
        [Required]
        [MaxLength(User.NameMaxLength)]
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
        [MaxLength(User.PhoneMaxLength)]
        [RegularExpression(
            CommonRegex.ALPHA_NUMERIC_HYPHEN_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "NATO / National Communications Network can only contain numbers, letters, hyphens and spaces.")]
        [DisplayName("NATO / National Communications Network")]
        public string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the users phone number.
        /// </summary>
        [Required]
        [MaxLength(User.PhoneMaxLength)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Phone number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the users Fax number.
        /// </summary>
        [MaxLength(User.PhoneMaxLength)]
        [RegularExpression(
            CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION,
            ErrorMessage = "Fax number is only allowed in international format omitting (+). Format is: (country code)(area code)(number) without spaces.")]
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the 1st line of the users address.
        /// </summary>
        [Required]
        [MaxLength(User.AddressMaxLength)]
        [DisplayName("Address Line 1")]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the 2nd line of the users address.
        /// </summary>
        [MaxLength(User.AddressMaxLength)]
        [DisplayName("Address Line 2")]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the 3rd line of the users address.
        /// </summary>
        [MaxLength(User.AddressMaxLength)]
        [DisplayName("Address Line 3")]
        public string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the city the users address is in.
        /// </summary>
        [Required]
        [MaxLength(User.AddressMaxLength)]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the state/county of the users address.
        /// </summary>
        [MaxLength(User.AddressMaxLength)]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the ZIP/Post code of the users address.
        /// </summary>
        [Required]
        [DataType(DataType.PostalCode)]
        [MaxLength(User.AddressMaxLength)]
        [DisplayName("ZIP Code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for Nationality drop-down.
        /// </summary>
        public IEnumerable<DataSelectListItem> Nationalities { get; set; }

        /// <summary>
        /// Gets or sets the nation of the users delegation.
        /// </summary>
        [Required]
        [DisplayName("Delegation")]
        public int? DelegationId { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for country drop-down.
        /// </summary>
        public IEnumerable<DataSelectListItem> Delegations { get; set; }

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

        /// <summary>
        /// Gets or sets the list of NATO grades for the NATO grade drop-down.
        /// </summary>
        public SelectList NatoGrades { get; set; }
    }
}