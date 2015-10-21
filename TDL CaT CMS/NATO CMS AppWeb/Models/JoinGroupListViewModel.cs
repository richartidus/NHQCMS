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
    /// View model used for the list on the Join group page.
    /// Adds extra properties to the Group view model.
    /// </summary>
    public class JoinGroupListViewModel : GroupViewModel
    {
        /// <summary>
        /// The users status in the group. Null for no account in group.
        /// </summary>
        public Account.AccountStatus? UserStatusInGroup { get; set; }

        /// <summary>
        /// The role the user has requested in the group.
        /// </summary>
        [Required]
        [DisplayName("Required User Type")]
        public Role? UserType { get; set; }

        /// <summary>
        /// List of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }
    }
}