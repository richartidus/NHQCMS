using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;
using System.Web.Mvc;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class PendingAccountsViewModel
    {
        public List<Account> PendingHoDApprovals;
        public List<Account> PendingManagerApprovals;
        public List<Account> PendingSupportStaffApprovals;
        public SelectList UserTypes { get; set; }
        public Role? ActualRole { get; set; }

        public PendingAccountsViewModel(List<Account> pendingHoDApprovals, List<Account> pendingManagerApprovals, List<Account> pendingSupportStaffApprovals)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerApprovals = pendingManagerApprovals;
            PendingSupportStaffApprovals = pendingSupportStaffApprovals;
        }
    }
}