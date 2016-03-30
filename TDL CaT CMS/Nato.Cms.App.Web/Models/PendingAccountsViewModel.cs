using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model containing pending access requests.
    /// </summary>
    public class PendingAccountsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PendingAccountsViewModel"/> class.
        /// </summary>
        /// <param name="pendingHoDApprovals">Account requests awaiting Head of Delegation approval.</param>
        /// <param name="pendingManagerApprovals">Account requests awaiting Group Manager approval.</param>
        /// <param name="pendingSupportStaffApprovals">Account requests awaiting Support Staff approval.</param>
        public PendingAccountsViewModel(
            List<PendingAccountApprovalViewModel> pendingHoDApprovals,
            List<PendingAccountApprovalViewModel> pendingManagerApprovals,
            List<PendingAccountApprovalViewModel> pendingSupportStaffApprovals)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerApprovals = pendingManagerApprovals;
            PendingSupportStaffApprovals = pendingSupportStaffApprovals;
        }

        /// <summary>
        /// Gets or sets the Pending requests for a Head of Delegations.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingHoDApprovals { get; set; }

        /// <summary>
        /// Gets or sets Pending requests for a Group Manager.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingManagerApprovals { get; set; }

        /// <summary>
        /// Gets or sets pending requests for a Support Staff.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingSupportStaffApprovals { get; set; }

        /// <summary>
        /// Gets or sets the role that has been selected by the approver.
        /// </summary>
        public Role? ActualRole { get; set; }
    }
}
