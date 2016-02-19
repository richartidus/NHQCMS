using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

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
        /// The pending accounts for HoD requested users.
        /// </summary>
        private IEnumerable<Account> _hodAccounts = new List<Account>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PendingAccountsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve repositories from.</param>
        public PendingAccountsViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Create a new <see cref="PendingAccountActionViewModel"/>, associating the default values for the class.
        /// </summary>
        /// <returns>Builder with the view model default values set.</returns>
        public PendingAccountsViewModelBuilder CreateViewModel()
        {
            return this;
        }

        /// <summary>
        /// Define the HoD accounts to use in the process of building the view model.
        /// </summary>
        /// <param name="accounts">Accounts to compose Hod approval requests from.</param>
        /// <returns>Builder with the HoD accounts set.</returns>
        public PendingAccountsViewModelBuilder WithHodAccounts(IEnumerable<Account> accounts)
        {
            _hodAccounts = accounts;
            return this;
        }

        /// <summary>
        /// Define the manager accounts to use in the process of building the view model.
        /// </summary>
        /// <param name="accounts">Accounts to compose Manager approval requests from.</param>
        /// <returns>Builder with the Manager accounts set.</returns>
        public PendingAccountsViewModelBuilder WithManagerAccounts(IEnumerable<Account> accounts)
        {
            return this;
        }

        /// <summary>
        /// Define the Support Staff accounts to use in the process of building the view model.
        /// </summary>
        /// <param name="accounts">Accounts to compose Support Staff approval requests from.</param>
        /// <returns>Builder with the Support Staff accounts set.</returns>
        public PendingAccountsViewModelBuilder WithSupportStaffAccounts(IEnumerable<Account> accounts)
        {
            return this;
        }

        /// <summary>
        /// Build the view model, using the accounts provided.
        /// </summary>
        /// <returns>View model containing the approval requests from the accounts provided.</returns>
        public PendingAccountsViewModel Build()
        {
            var hodAccountsViewModels = GetAccountsViewModel(_hodAccounts);
            return new PendingAccountsViewModel(hodAccountsViewModels, new List<PendingAccountApprovalViewModel>(), new List<PendingAccountApprovalViewModel>());
        }

        /// <summary>
        /// Convert a list of accounts into a view model.
        /// </summary>
        /// <param name="accounts">Accounts to convert into view models.</param>
        /// <returns>A view model constructed from the accounts provided.</returns>
        private List<PendingAccountApprovalViewModel> GetAccountsViewModel(IEnumerable<Account> accounts)
        {
            var accountsViewModels = new List<PendingAccountApprovalViewModel>();
            foreach (var account in accounts)
            {
                var userTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Role>(typeof(ShowOnRequestAccessPageAttribute));
                accountsViewModels.Add(new PendingAccountApprovalViewModel(account, userTypes));
            }

            return accountsViewModels;
        }
    }
}