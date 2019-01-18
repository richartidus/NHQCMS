using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorViewModelBuilder : IDeleteUserDocumentOriginatorViewModelBuilder
    {
        /// <summary>
        /// Service for deleting a <see cref="User"/>.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// The <see cref="User"/> to validate and build the <see cref="DeleteUserDocumentOriginatorViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The <see cref="DeleteUserDocumentOriginatorRequest"/>The <see cref="DeleteUserDocumentOriginatorRequest"/>to initialize the <see cref="DeleteUserDocumentOriginatorViewModel"/> with.
        /// </summary>
        private DeleteUserDocumentOriginatorRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        public DeleteUserDocumentOriginatorViewModelBuilder(
            IDeleteUserService deleteUserService)
        {
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentOriginatorViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentOriginatorRequest"/> to initialize the <see cref="DeleteUserDocumentOriginatorViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserDocumentOriginatorRequest"/> to initialize the <see cref="DeleteUserDocumentOriginatorViewModel"/>.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentOriginatorViewModelBuilder SetDomainModel(
            DeleteUserDocumentOriginatorRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserDocumentOriginatorViewModel"/>.</returns>
        public DeleteUserDocumentOriginatorViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserDocumentOriginatorViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserDocumentOriginatorViewModel
                {
                    UserId = _user.Id,
                    Documents = _deleteUserService.GetOriginatorUserDocuments(_user)
                        .Select(document => new DeleteUserDocumentOriginatorItemViewModel(document))
                };
            }
            else
            {
                viewModel = new DeleteUserDocumentOriginatorViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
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