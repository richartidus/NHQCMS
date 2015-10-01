using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a users group account.
    /// </summary>
    public class AccountViewModel
    {
        /// <summary>
        /// The ID of the account.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the group the account is for.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// The status of the account.
        /// </summary>
        public Account.AccountStatus Status { get; set; }

        /// <summary>
        /// The role the users account has in the group.
        /// </summary>
        public Role Role { get; set; }

        /// <summary>
        /// If the account has been approved by a Head of Delegation.
        /// </summary>
        [DisplayName("Approved by Head of Delegation")]
        public bool ApprovedByHeadOfDelegation { get; set; }

        /// <summary>
        /// If the account has been approved by a group manager.
        /// </summary>
        [DisplayName("Approved by Manager")]
        public bool ApprovedByManager { get; set; }
    }
}