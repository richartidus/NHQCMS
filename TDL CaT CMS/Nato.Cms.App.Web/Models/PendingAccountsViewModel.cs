using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;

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
        /// <param name="pendingManagerActivations">Account requests awaiting Group Manager activations.</param>
        /// <param name="pendingSuperUserActivations">Account requests awaiting Super User activations.</param>
        public PendingAccountsViewModel(
            List<PendingAccountApprovalViewModel> pendingHoDApprovals,
            List<PendingAccountApprovalViewModel> pendingManagerActivations,
            List<PendingAccountApprovalViewModel> pendingSuperUserActivations)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerActivations = pendingManagerActivations;
            PendingSuperUserActivations = pendingSuperUserActivations;
        }

        /// <summary>
        /// Gets or sets the Pending requests for a Head of Delegations.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingHoDApprovals { get; set; }

        /// <summary>
        /// Gets or sets Pending requests for a Group Manager.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingManagerActivations { get; set; }

        /// <summary>
        /// Gets or sets pending requests for a Super User.
        /// </summary>
        public List<PendingAccountApprovalViewModel> PendingSuperUserActivations { get; set; }

        /// <summary>
        /// Gets or sets the role that has been selected by the approver.
        /// </summary>
        public AccountRole? ActualRole { get; set; }
    }
}
