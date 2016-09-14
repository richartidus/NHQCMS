using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.Accounts
{
    /// <summary>
    /// Builder for the <see cref="DeleteAccountViewModel"/>.
    /// </summary>
    public class DeleteAccountViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// Account to construct the view model from.
        /// </summary>
        private Account _account;

        /// <summary>
        /// Existing view model to construct the view model from.
        /// </summary>
        private DeleteAccountViewModel _viewModel;

        /// <summary>
        /// Boolean value indicating whether the view model is for a <see cref="User"/> that is the last <see cref="AccountRole.HeadOfDelegation"/>
        /// for the <see cref="Group"/>.
        /// </summary>
        private bool _isLastHod;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAccountViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        public DeleteAccountViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(UnitOfWork), $"Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Associate the <see cref="Account"/> to construct the view model from.
        /// </summary>
        /// <param name="account"> The <see cref="Account"/> to construct the view model from.</param>
        /// <returns>Current builder instance.</returns>
        public DeleteAccountViewModelBuilder WithAccount(Account account)
        {
            _account = account;
            return this;
        }

        /// <summary>
        /// Associate the <see cref="DeleteAccountViewModel"/> to construct the view model from.
        /// </summary>
        /// <param name="viewModel">The view model to construct the view model from.</param>
        /// <returns>Current builder instance.</returns>
        public DeleteAccountViewModelBuilder WithViewModel(DeleteAccountViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Associate whether the user is the last <see cref="AccountRole.HeadOfDelegation"/> within the
        /// <see cref="Group"/>.
        /// </summary>
        /// <param name="isLastHod">Boolean value to associate.</param>
        /// <returns>Current builder instance.</returns>
        /// <remarks>Supplying true will construct the <see cref="DeleteAccountViewModel.AvailableHods"/> select list.</remarks>
        public DeleteAccountViewModelBuilder IsLastHod(bool isLastHod)
        {
            _isLastHod = isLastHod;
            return this;
        }

        /// <summary>
        /// Construct the view model.
        /// </summary>
        /// <returns>View model, constructed from the models provided.</returns>
        public DeleteAccountViewModel Build()
        {
            var viewModel = _viewModel ?? new DeleteAccountViewModel();
            if (_account != null)
            {
                viewModel.AccountId = _account.Id;
                viewModel.GroupName = _account.Group.Name;
                viewModel.Role = _account.Role;
                viewModel.UserDisplayName = _account.User.DisplayName;
                viewModel.UserEmail = _account.User.Email;
                viewModel.UserId = _account.User.Id;
                viewModel.AvailableHods = GetAvailableHods();
                viewModel.IsLastHod = _isLastHod;
            }

            return viewModel;
        }

        /// <summary>
        /// Return the available users to be selected for the new <see cref="AccountRole.HeadOfDelegation"/> role.
        /// </summary>
        /// <returns>Select list for the users available to be selected for the new <see cref="AccountRole.HeadOfDelegation"/>.</returns>
        private SelectList GetAvailableHods()
        {
            var availableHods = new List<Account>();
            if (_isLastHod)
            {
                availableHods = _unitOfWork.GetRepository<Account>()
                    .Get(account => account.Status == AccountStatus.Activated)
                    .Where(account => account.Role == AccountRole.User)
                    .Where(account => account.Group.Id == _account.Group.Id)
                    .Where(account => account.User.GetParticipatingEntity().Id == _account.User.GetParticipatingEntity().Id)
                    .Where(account => account.Id != _account.Id)
                    .ToList();
            }

            return new SelectList(availableHods, "Id", "User.DisplayName");
        }
    }
}