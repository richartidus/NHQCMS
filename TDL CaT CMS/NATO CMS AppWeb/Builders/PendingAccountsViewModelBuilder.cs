using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Class for the construction of a <see cref="PendingAccountsViewModel"/>.
    /// </summary>
    public class PendingAccountsViewModelBuilder
    {
        /// <summary>
        /// Unit of work to retrieve repositories from.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="PendingAccountsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve repositories from.</param>
        public PendingAccountsViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public PendingAccountsViewModelBuilder CreateViewModel()
        {
            return this;
        }

        public PendingAccountsViewModelBuilder WithHodAccounts(IEnumerable<Account> accounts)
        {
            return this;
        }

        public PendingAccountsViewModelBuilder WithManagerAccounts(IEnumerable<Account> accounts)
        {
            return this;
        }

        public PendingAccountsViewModelBuilder WithSupportStaffAccounts(IEnumerable<Account> accounts)
        {
            return this;
        }

        public PendingAccountsViewModel Build()
        {
            return new PendingAccountsViewModel(new List<PendingAccountApprovalViewModel>(), new List<PendingAccountApprovalViewModel>(), new List<PendingAccountApprovalViewModel>());
        }
    }
}