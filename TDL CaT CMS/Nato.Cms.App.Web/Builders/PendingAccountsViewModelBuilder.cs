using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Class for the construction of a <see cref="PendingAccountsViewModel"/>.
    /// </summary>
    public class PendingAccountsViewModelBuilder
    {
        /// <summary>
        /// Builder to get roles allowed for User Type selections.
        /// </summary>
        private readonly AllowedRolesBuilder _allowedRolesBuilder;

        /// <summary>
        /// The pending accounts for HoD requested users.
        /// </summary>
        private IEnumerable<Account> _hodAccounts = new List<Account>();

        /// <summary>
        /// The pending accounts for Manager requested users.
        /// </summary>
        private IEnumerable<Account> _managerAccounts = new List<Account>();

        /// <summary>
        /// The pending accounts for Support Staff requested users.
        /// </summary>
        private IEnumerable<Account> _supportStaffAccounts = new List<Account>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PendingAccountsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to retrieve repositories from.</param>
        public PendingAccountsViewModelBuilder(UnitOfWork unitOfWork)
        {
            _allowedRolesBuilder = new AllowedRolesBuilder(
                unitOfWork.GetRepository<Group>(),
                unitOfWork.GetRepository<Nation>(),
                unitOfWork.GetRepository<SupportStaff>());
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
            _managerAccounts = accounts;
            return this;
        }

        /// <summary>
        /// Define the Support Staff accounts to use in the process of building the view model.
        /// </summary>
        /// <param name="accounts">Accounts to compose Support Staff approval requests from.</param>
        /// <returns>Builder with the Support Staff accounts set.</returns>
        public PendingAccountsViewModelBuilder WithSupportStaffAccounts(IEnumerable<Account> accounts)
        {
            _supportStaffAccounts = accounts;
            return this;
        }

        /// <summary>
        /// Build the view model, using the accounts provided.
        /// </summary>
        /// <returns>View model containing the approval requests from the accounts provided.</returns>
        public PendingAccountsViewModel Build()
        {
            var hodAccountsViewModels = GetAccountsViewModel(_hodAccounts);
            var managerAccountsViewModels = GetAccountsViewModel(_managerAccounts);
            var supportAccountsViewModels = GetAccountsViewModel(_supportStaffAccounts);
            return new PendingAccountsViewModel(hodAccountsViewModels, managerAccountsViewModels, supportAccountsViewModels);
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
                var userTypes = GetAvailableUserTypesForApprovalRequest(account);
                accountsViewModels.Add(new PendingAccountApprovalViewModel(account, userTypes));
            }

            return accountsViewModels;
        }

        /// <summary>
        /// Return a select list of the correct user types for the account request.
        /// </summary>
        /// <param name="account">Account to construct user types from.</param>
        /// <returns>A select list of the correct user types for the account request.</returns>
        private SelectList GetAvailableUserTypesForApprovalRequest(Account account)
        {
            var allowedRoles = _allowedRolesBuilder
                .SetAccessRequest((AccessRequest)account)
                .Build();

            return WebEnumHelper.GetSelectListFromEnumList(allowedRoles);
        }
    }
}