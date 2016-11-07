using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Services.EntityServices.DistributionLists;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// Builder to update a <see cref="DistributionList"/> from a view model.
    /// </summary>
    public class UpdateDistributionListDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service to use when working with <see cref="DistributionList"/> entities.
        /// </summary>
        private readonly DistributionListService _distributionListService;

        /// <summary>
        /// View model to update the domain model from.
        /// </summary>
        private UpdateDistributionListViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDistributionListDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service to use when working with <see cref="User"/> entities.</param>
        /// <param name="distributionListService">
        /// Service to use when working with <see cref="DistributionList"/> entities.
        /// </param>
        public UpdateDistributionListDomainModelBuilder(
            IUserService userService,
            DistributionListService distributionListService)
        {
            if (userService == null)
            {
                throw new ArgumentNullException(nameof(userService));
            }

            if (distributionListService == null)
            {
                throw new ArgumentNullException(nameof(distributionListService));
            }

            _userService = userService;
            _distributionListService = distributionListService;
        }

        /// <summary>
        /// Sets the view model to update the domain model from.
        /// </summary>
        /// <param name="viewModel">View model to use as data source.</param>
        /// <returns>Updated builder.</returns>
        public UpdateDistributionListDomainModelBuilder SetViewModel(UpdateDistributionListViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Updates the domain object.
        /// </summary>
        /// <returns>Updated domain object.</returns>
        public DistributionList Build()
        {
            Validate();

            // Get the list from the data store.
            var distributionList = _distributionListService.Get(_viewModel.Id);

            // Update the name.
            distributionList.Name = _viewModel.Name;

            // Reset the users property before re-populating it.
            distributionList.Users.Clear();

            // Get selected users from the data store and add them to the list.
            var selectedUsers = _viewModel.IncludedUsers.SelectedUsers
                .Select(selectedUser => _userService.Get(selectedUser.Id));
            foreach (var selectedUser in selectedUsers)
            {
                distributionList.Users.Add(selectedUser);
            }

            return distributionList;
        }

        /// <summary>
        /// Ensures the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
            }

            if (_viewModel.IncludedUsers.SelectedUsers.Any() == false)
            {
                throw new ModelInvalidException(
                    nameof(_viewModel.IncludedUsers),
                    "At least one user must be included.");
            }
        }
    }
}