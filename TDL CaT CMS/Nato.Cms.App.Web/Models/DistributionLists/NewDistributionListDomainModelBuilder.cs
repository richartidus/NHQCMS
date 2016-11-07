using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// Builder to create <see cref="DistributionList"/> from a view model.
    /// </summary>
    public class NewDistributionListDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// View model to build the domain model from.
        /// </summary>
        private NewDistributionListViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewDistributionListDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service to use when working with <see cref="User"/> entities.</param>
        public NewDistributionListDomainModelBuilder(IUserService userService)
        {
            if (userService == null)
            {
                throw new ArgumentNullException(nameof(userService));
            }

            _userService = userService;
        }

        /// <summary>
        /// Sets the view model to populate the domain model from.
        /// </summary>
        /// <param name="viewModel">View model to use as data source.</param>
        /// <returns>Updated builder.</returns>
        public NewDistributionListDomainModelBuilder SetViewModel(NewDistributionListViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Creates the domain object.
        /// </summary>
        /// <returns>Created domain object.</returns>
        public DistributionList Build()
        {
            Validate();

            // Create the new list.
            var distributionList = new DistributionList(_viewModel.Name);

            // Get selected users from the data store and add them to the new list.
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