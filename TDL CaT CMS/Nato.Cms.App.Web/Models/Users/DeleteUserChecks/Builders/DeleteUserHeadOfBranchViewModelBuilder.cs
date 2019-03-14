using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.
    /// </summary>
    public class DeleteUserHeadOfBranchViewModelBuilder : IDeleteUserHeadOfBranchViewModelBuilder
    {
        /// <summary>
        /// The <see cref="DeleteUserHeadOfBranchValidator"/> to check the details from.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchValidator _validator;

        /// <summary>
        /// Service for deleting a <see cref="User"/>.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interacting with <see cref="Branch"/>.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// The <see cref="DeleteUserHeadOfBranchRequest"/> to build the <see cref="DeleteUserHeadOfBranchViewModel"/> with.
        /// </summary>
        private DeleteUserHeadOfBranchRequest _domainModel;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchViewModelBuilder"/> class.
        /// </summary>
        /// <param name="validator">The <see cref="DeleteUserHeadOfBranchValidator"/> to get the check details from .</param>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        /// <param name="branchService">Service to interact with <see cref="Branch"/> entities.</param>
        public DeleteUserHeadOfBranchViewModelBuilder(
            IDeleteUserHeadOfBranchValidator validator,
            IDeleteUserService deleteUserService,
            IBranchService branchService)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserHeadOfBranchViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserHeadOfBranchRequest"/> to initialize the <see cref="DeleteUserHeadOfBranchViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserHeadOfBranchRequest"/> to initialize the <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserHeadOfBranchViewModelBuilder SetDomainModel(
            DeleteUserHeadOfBranchRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        /// <returns>THe built <see cref="DeleteUserHeadOfBranchViewModel"/>.</returns>
        public DeleteUserHeadOfBranchViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserHeadOfBranchViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserHeadOfBranchViewModel()
                {
                    UserId = _user.Id
                };
                if (_validator.CanBeDeleted(_user) == false)
                {
                    viewModel.Branches = _branchService.GetAll(true)
                        .Where(b => b.BranchHead == _user)
                        .Select(branch => new DeleteUserHeadOfBranchItemViewModel(branch))
                        .ToList();
                }
            }
            else
            {
                viewModel = new DeleteUserHeadOfBranchViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        public void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}