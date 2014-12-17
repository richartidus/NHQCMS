using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for the list on the Join group page.
    /// Adds extra properties to the Group view model.
    /// </summary>
    public class JoinGroupViewModel : GroupViewModel
    {
        /// <summary>
        /// The users status in the group. Null for no account in group.
        /// </summary>
        public Account.AccountStatus? UserStatusInGroup { get; set; }
    }
}