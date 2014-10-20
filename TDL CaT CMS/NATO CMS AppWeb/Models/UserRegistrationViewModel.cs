using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a users registration.
    /// </summary>
    public class UserRegistrationViewModel
    {
        /// <summary>
        /// The first name of the user.
        /// </summary>
        [Required]
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [Required]
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// The ID of the users group.
        /// </summary>
        [Required]
        [DisplayName("Group")]
        public int GroupId { get; set; }

        /// <summary>
        /// The ID of the users nationality.
        /// </summary>
        [Required]
        [DisplayName("Nationality")]
        public int NationId { get; set; }

        /// <summary>
        /// List of groups for group dropdown.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// List of nations for nationality dropdown.
        /// </summary>
        public SelectList Nations { get; set; }
    }
}