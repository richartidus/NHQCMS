using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserLastGroupManagerViewModelBuilder"/>
    /// </summary>
    public class DeleteUserLastGroupManagerViewModelBuilder : IDeleteUserLastGroupManagerViewModelBuilder
    {
        /// <summary>
        /// The validator to check the details from.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerValidator _validator;

        /// <summary>
        /// Service for deleting users.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interaction with <see cref="Group"/> entitities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserLastGroupManagerViewModel"/> with.
        /// </summary>
        private DeleteUserLastGroupManagerRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerViewModelBuilder"/> class.
        /// </summary>
        /// <param name="validator">The validator to get the check details from .</param>
        /// <param name="deleteUserService">Service for deleting a user.</param>
        /// <param name="groupService">Service to interact with <see cref="Group"/> entities.</param>
        public DeleteUserLastGroupManagerViewModelBuilder(
            IDeleteUserLastGroupManagerValidator validator,
            IDeleteUserService deleteUserService,
            IGroupService groupService)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserLastGroupManagerViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserLastGroupManagerRequest"/> to the view <see cref="DeleteUserHeadOfBranchViewModel"/> with,
        /// </summary>
        /// <param name="deleteUserLastGroupManagerRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserLastGroupManagerViewModelBuilder SetDomainModel(
            DeleteUserLastGroupManagerRequest deleteUserLastGroupManagerRequest)
        {
            _domainModel = deleteUserLastGroupManagerRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        public DeleteUserLastGroupManagerViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserLastGroupManagerViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserLastGroupManagerViewModel()
                {
                    UserId = _user.Id
                };
                if (_validator.IsValid(_user) == false)
                {
                    var usersManagerAccounts = _user.Accounts
                        .Where(a => a.Status == Nato.Cms.Domain.Models.Enums.AccountStatus.Activated
                            && a.Role == Nato.Cms.Domain.Models.Enums.AccountRole.GroupManager)
                        .ToList();
                    var groups = usersManagerAccounts
                        .Select(g => g.Group)
                        .Where(g => g.Accounts
                            .Where(a => a.Role == Nato.Cms.Domain.Models.Enums.AccountRole.GroupManager)
                            .Count() < 2)
                            .Select(group => new DeleteUserLastGroupManagerItemViewModel(group));
                    viewModel.Groups = groups;
                }
            }
            else
            {
                viewModel = new DeleteUserLastGroupManagerViewModel(_domainModel);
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
