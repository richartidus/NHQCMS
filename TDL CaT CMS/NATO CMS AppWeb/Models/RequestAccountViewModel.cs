using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for submitting a request to join a group.
    /// </summary>
    public class RequestAccountViewModel
    {
        /// <summary>
        /// The ID of the group to join.
        /// </summary>
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// The role the user would like within the new group.
        /// </summary>
        [Required]
        [DisplayName("User Type")]
        public Role UserType { get; set; }

        /// <summary>
        /// The reason the user is requesting access to a group.
        /// </summary>
        [Required]
        [DisplayName("Reason for Request")]
        public string Reason { get; set; }

        /// <summary>
        /// The name of the group the request is for. Only used in the view.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// List of roles the user can request to have in the group. Only used in the view.
        /// </summary>
        public SelectList UserTypes { get; set; }
    }
}