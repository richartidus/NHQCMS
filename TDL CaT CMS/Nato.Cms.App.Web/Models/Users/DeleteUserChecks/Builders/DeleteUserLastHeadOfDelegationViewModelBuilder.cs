using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/>
    /// </summary>
    public class DeleteUserLastHeadOfDelegationViewModelBuilder : IDeleteUserLastHeadOfDelegationViewModelBuilder
    {
        /// <summary>
        /// The validator to check the details from.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationValidator _validator;

        /// <summary>
        /// Service for deleting users.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interaction with <see cref="Group"/> entitities.
        /// </summary>
        private readonly IGroupService _groupService;


        /// <summary>
        /// Service for interaction with <see cref="Account"/> entitities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserLastHeadOfDelegationRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with.
        /// </summary>
        private DeleteUserLastHeadOfDelegationRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="validator">The validator to get the check details from.</param>
        /// <param name="deleteUserService">Service for deleting a user.</param>
        /// <param name="groupService">Service to interact with <see cref="Group"/> entities.</param>
        /// <param name="accountService">Service to interact with <see cref="Account"/> entities.</param>
        public DeleteUserLastHeadOfDelegationViewModelBuilder(
            IDeleteUserLastHeadOfDelegationValidator validator,
            IDeleteUserService deleteUserService,
            IGroupService groupService,
            IAccountService accountService)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null");

        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastHeadOfDelegationRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastHeadOfDelegationRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserLastHeadOfDelegationViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserLastHeadOfDelegationRequest"/> to the view <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with,
        /// </summary>
        /// <param name="deleteLastHeadOfDelegationRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserLastHeadOfDelegationViewModelBuilder SetDomainModel(
            DeleteUserLastHeadOfDelegationRequest deleteLastHeadOfDelegationRequest)
        {
            _domainModel = deleteLastHeadOfDelegationRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</returns>
        public DeleteUserLastHeadOfDelegationViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserLastHeadOfDelegationViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserLastHeadOfDelegationViewModel()
                {
                    UserId = _user.Id
                };
                if (_validator.IsValid(_user) == false)
                {
                    var groups = _accountService.GetGroupsWithLastInRoleForUser(_user, AccountRole.HeadOfDelegation);
                    viewModel.Groups = groups.Select(group => new DeleteUserLastHeadOfDelegationItemViewModel(group));
                }
            }
            else
            {
                viewModel = new DeleteUserLastHeadOfDelegationViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Method for ensureing the builder is in the correct state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}
