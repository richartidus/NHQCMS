using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class PendingAccountsViewModel
    {
        public List<PendingAccountApprovalViewModel> PendingHoDApprovals { get; set; }

        public List<PendingAccountApprovalViewModel> PendingManagerApprovals;

        public List<PendingAccountApprovalViewModel> PendingSupportStaffApprovals;

        public PendingAccountsViewModel(
            List<PendingAccountApprovalViewModel> pendingHoDApprovals,
            List<PendingAccountApprovalViewModel> pendingManagerApprovals,
            List<PendingAccountApprovalViewModel> pendingSupportStaffApprovals)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerApprovals = pendingManagerApprovals;
            PendingSupportStaffApprovals = pendingSupportStaffApprovals;
        }
    }
}
