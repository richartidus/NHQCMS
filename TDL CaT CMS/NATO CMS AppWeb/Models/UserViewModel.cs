using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a users registration.
    /// </summary>
    public class UserViewModel
    {
        /// <summary>
        /// The ID of the users group.
        /// </summary>
        [Required]
        [DisplayName("Group")]
        public int GroupId { get; set; }

        /// <summary>
        /// The users NATO Rank or Title.
        /// </summary>
        [Required]
        [DisplayName("NATO Rank / Title")]
        public int NatoRankTitleId { get; set; }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [Required]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        [Required]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// The ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// The ID of the service the user belongs to
        /// </summary>
        [Required]
        [DisplayName("Service")]
        public int ServiceId { get; set; }

        [Required]
        public string Organisation { get; set; }

        [Required]
        [DisplayName("Position / Job Title")]
        public string Position { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.EmailAddress)]
        [DisplayName("Additional Email")]
        public string AdditionalEmail { get; set; }

        [Required]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

        [Required]
        [DisplayName("NSN / DSN")]
        public string NsnDsn { get; set; }

        [DataType(DataType.PhoneNumber)]
        public string Fax { get; set; }

        [DisplayName("Additional Address Information")]
        [DataType(DataType.MultilineText)]
        public string AdditionalAddressInfo { get; set; }

        [Required]
        public string Street { get; set; }

        [Required]
        [DisplayName("House Number / Name")]
        public string HouseNo { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        [DataType(DataType.PostalCode)]
        [DisplayName("ZIP Code")]
        public string ZipCode { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string Country { get; set; }


        /// <summary>
        /// List of groups for group dropdown.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// List of nations for nationality dropdown.
        /// </summary>
        public SelectList Nations { get; set; }

        /// <summary>
        /// List of services for service dropdown.
        /// </summary>
        public SelectList Services { get; set; }

        /// <summary>
        /// List of NATO ranks and titles for Rank/Title dropdown.
        /// </summary>
        public SelectList NatoRankTitles { get; set; }
    }
}