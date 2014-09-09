using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used in views related to the Membership model
    /// </summary>
    public class MembershipViewModel
    {
        /// <summary>
        /// Unique ID of the membership
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the membership
        /// </summary>
        [Required, MaxLength(60)]
        public string Name { get; set; }
    }
}