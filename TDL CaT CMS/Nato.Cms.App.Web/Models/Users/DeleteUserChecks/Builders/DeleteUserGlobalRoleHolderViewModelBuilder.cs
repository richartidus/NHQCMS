using System;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
    /// </summary>
    public class DeleteUserGlobalRoleHolderViewModelBuilder : IDeleteUserGlobalRoleHolderViewModelBuilder
    {
        /// <summary>
        /// The <see cref="DeleteUserGlobalRoleValidator"/> to get the check details from.
        /// </summary>
        private readonly IDeleteUserGlobalRoleValidator _validator;

        /// <summary>
        /// The <see cref="User"/> to validate and build the <see cref="DeleteUserGlobalRoleHolderViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The <see cref="DeleteUserGlobalRoleRequest"/> to build the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with.
        /// </summary>
        private DeleteUserGlobalRoleRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleHolderViewModelBuilder"/> class.
        /// </summary>
        /// <param name="globalRoleValidator">The validator to get the check details from.</param>
        public DeleteUserGlobalRoleHolderViewModelBuilder(IDeleteUserGlobalRoleValidator globalRoleValidator)
        {
            _validator = globalRoleValidator
                ?? throw new ArgumentNullException(nameof(globalRoleValidator), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleHolderViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserGlobalRoleHolderViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserGlobalRoleRequest"/> to initialize the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserGlobalRoleRequest"/> to initialize the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserGlobalRoleHolderViewModelBuilder SetDomainModel(DeleteUserGlobalRoleRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</returns>
        public DeleteUserGlobalRoleHolderViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserGlobalRoleHolderViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserGlobalRoleHolderViewModel()
                {
                    UserId = _user.Id,
                    IsDirector = _validator.IsDirector(_user),
                    IsDeputyDirector = _validator.IsDeputyDirector(_user),
                    IsNationalCoViceChairman = _validator.IsNationalCoViceChairman(_user),
                    IsDgims = _validator.IsDgims(_user),
                    IsLastiHubPublishingMember = _validator.IsLastMemberOfIHubPublishing(_user)
                };
            }
            else
            {
                viewModel = new DeleteUserGlobalRoleHolderViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null &&
                _domainModel == null)
            {
                throw new BuilderException($"{nameof(SetUser)} or {nameof(SetDomainModel)} not called", $"{nameof(_user)} and {nameof(_domainModel)}");
            }
        }
    }
}