using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// A view model representing a single account awaiting approval.
    /// </summary>
    public class PendingAccountApprovalViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PendingAccountApprovalViewModel"/> class.
        /// </summary>
        /// <param name="account">Account that is pending approval.</param>
        /// <param name="userTypes">User Types that the account can be approved as.</param>
        public PendingAccountApprovalViewModel(Account account, SelectList userTypes)
        {
            Account = account;
            UserTypes = userTypes;
        }

        /// <summary>
        /// Gets and sets the account that is pending approval.
        /// </summary>
        public Account Account { get; set; }

        /// <summary>
        /// Gets and sets the types of user that the account can be approved as.
        /// </summary>
        public SelectList UserTypes { get; set; }

        /// <summary>
        /// Gets and sets the role that was selected by the approver.
        /// </summary>
        public Role? ActualRole { get; set; }
    }
}