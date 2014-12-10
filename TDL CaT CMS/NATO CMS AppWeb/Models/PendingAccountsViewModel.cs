using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class PendingAccountsViewModel
    {
        public List<Account> PendingHoDApprovals;
        public List<Account> PendingManagerApprovals;
        public SelectList UserTypes { get; set; }
        public Account.Roles? ActualRole { get; set; }

        public PendingAccountsViewModel(List<Account> pendingHoDApprovals, List<Account> pendingManagerApprovals)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerApprovals = pendingManagerApprovals;
        }
    }
}