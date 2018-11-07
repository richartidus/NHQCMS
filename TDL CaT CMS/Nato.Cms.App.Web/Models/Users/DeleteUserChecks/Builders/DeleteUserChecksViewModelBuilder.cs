using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
    /// </summary>
    public class DeleteUserChecksViewModelBuilder
    {
        /// <summary>
        /// Validator to get the details for the delete user checks from.
        /// </summary>
        private readonly DeleteUserValidator _validator;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        private readonly DeleteUserGlobalRoleHolderViewModelBuilder _globalRoleHolderViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        private readonly DeleteUserDocumentOriginatorViewModelBuilder _documentOriginatorCheckViewModelBuilder;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserChecksViewModel"/> with.
        /// </summary>
        private DeleteUserRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserValidator">The validator to get the check details from.</param>
        public DeleteUserChecksViewModelBuilder(DeleteUserValidator deleteUserValidator)
        {
            _validator = deleteUserValidator
                ?? throw new ArgumentNullException(nameof(deleteUserValidator), "Cannot be null");
            _globalRoleHolderViewModelBuilder = new DeleteUserGlobalRoleHolderViewModelBuilder(_validator.GlobalRoleValidator);
            _documentOriginatorCheckViewModelBuilder = new DeleteUserDocumentOriginatorViewModelBuilder(_validator.DocumentOriginatorValidator);
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set</param>
        /// <returns>This builder</returns>
        public DeleteUserChecksViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the domain model to build the <see cref="DeleteUserChecksViewModel"/> with.
        /// </summary>
        /// <param name="deleteUserRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public DeleteUserChecksViewModelBuilder SetDomainModel(DeleteUserRequest deleteUserRequest)
        {
            _domainModel = deleteUserRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        public DeleteUserChecksViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserChecksViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserChecksViewModel()
                {
                    UserId = _user.Id,
                    GlobalRoleHolderModel = BuildGlobalRoleHolderViewModel(),
                    DocumentOriginatorCheckModel = BuildDocumentOriginatorCheckViewModel()
                };
            }
            else
            {
                viewModel = new DeleteUserChecksViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        private DeleteUserGlobalRoleHolderViewModel BuildGlobalRoleHolderViewModel()
        {
            var viewModel = default(DeleteUserGlobalRoleHolderViewModel);
            if (_domainModel == null)
            {
                viewModel = _globalRoleHolderViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _globalRoleHolderViewModelBuilder
                    .SetDomainModel(_domainModel.GlobalRoleCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentOriginatorViewModel"/>.</returns>
        private DeleteUserDocumentOriginatorViewModel BuildDocumentOriginatorCheckViewModel()
        {
            var viewModel = default(DeleteUserDocumentOriginatorViewModel);
            if (_domainModel == null)
            {
                viewModel = _documentOriginatorCheckViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _documentOriginatorCheckViewModelBuilder
                    .SetDomainModel(_domainModel.DocumentOriginatorCheck)
                    .Build();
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