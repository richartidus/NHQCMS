using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.RequestAccessService;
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
        /// Request Access Service for working with the requesting of access to the system.
        /// </summary>
        private readonly RequestAccessService _requestAccessService;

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
            _unitOfWork = unitOfWork;
            _requestAccessService = new RequestAccessService(_unitOfWork);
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
            var userTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Role>(typeof(ShowOnRequestAccessPageAttribute));
            if (!_requestAccessService.GroupHasUsers(account.Group, account.User.Nationality))
            {
                var items = new Dictionary<int, string>();
                items.Add((int)Role.NatoHeadOfDelegation, EnumHelper.GetValueDisplayName<Role>(Role.NatoHeadOfDelegation));
                userTypes = new SelectList(items, "key", "value");
            }

            return userTypes;
        }
    }
}