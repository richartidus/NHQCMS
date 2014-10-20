using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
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

        public SelectList Groups { get; set; }
    }
}