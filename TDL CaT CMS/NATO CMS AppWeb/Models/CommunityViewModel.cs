using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used in views related to the Community model
    /// </summary>
    public class CommunityViewModel
    {
        /// <summary>
        /// Unique ID of the community
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the community
        /// </summary>
        [Required, MaxLength(60)]
        public string Name { get; set; }

        /// <summary>
        /// The abbreviation of the community.
        /// </summary>
        [Required]
        [MaxLength(Community.ABBREVIATION_MAX_LENGTH, ErrorMessage = "Abbreviation cannot exceed {1} characters.")]
        public string Abbreviation { get; set; }
    }
}
