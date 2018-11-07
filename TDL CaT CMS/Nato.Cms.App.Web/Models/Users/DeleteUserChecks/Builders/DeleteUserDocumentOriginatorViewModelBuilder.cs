using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorViewModelBuilder
    {
        /// <summary>
        /// The validaotr to get the check details from.
        /// </summary>
        private readonly DeleteUserDocumentOriginatorValidator _validator;

        /// <summary>
        /// The <see cref="User"/> to validate and build the <see cref="DeleteUserDocumentOriginatorViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserDocumentOriginatorViewModel"/> with.
        /// </summary>
        private DeleteUserDocumentOriginatorRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserDocumentOriginatorValidator">The validator to get the check details from.</param>
        public DeleteUserDocumentOriginatorViewModelBuilder(
            DeleteUserDocumentOriginatorValidator deleteUserDocumentOriginatorValidator)
        {
            _validator = deleteUserDocumentOriginatorValidator
                ?? throw new ArgumentNullException(nameof(deleteUserDocumentOriginatorValidator), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public DeleteUserDocumentOriginatorViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentOriginatorRequest"/> to build the view <see cref="DeleteUserDocumentOriginatorViewModel"/> with.
        /// </summary>
        /// <param name="deleteUserDocumentOriginatorRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public DeleteUserDocumentOriginatorViewModelBuilder SetDomainModel(
            DeleteUserDocumentOriginatorRequest deleteUserDocumentOriginatorRequest)
        {
            _domainModel = deleteUserDocumentOriginatorRequest;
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
                viewModel = new DeleteUserDocumentOriginatorViewModel();
                viewModel.UserId = _user.Id;
                if (_validator.IsValid(_user) == false)
                {
                    viewModel.Documents = _validator.GetOriginatorsDocuments(_user)
                        .Select(document => new DeleteUserDocumentOriginatorItemViewModel(document));
                }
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
            if (_user == null &&
                _domainModel == null)
            {
                throw new BuilderException($"{nameof(SetUser)} or {nameof(SetDomainModel)} not called", $"{nameof(_user)} and {nameof(_domainModel)}");
            }
        }
    }
}