using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class PendingAccountsViewModel
    {
        public List<Account> PendingHoDApprovals;
        public List<Account> PendingManagerApprovals;

        public PendingAccountsViewModel(List<Account> pendingHoDApprovals, List<Account> pendingManagerApprovals)
        {
            PendingHoDApprovals = pendingHoDApprovals;
            PendingManagerApprovals = pendingManagerApprovals;
        }
    }
}