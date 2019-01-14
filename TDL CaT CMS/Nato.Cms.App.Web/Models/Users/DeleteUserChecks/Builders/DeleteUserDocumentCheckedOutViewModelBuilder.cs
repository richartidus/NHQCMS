using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
    /// </summary>
    public class DeleteUserDocumentCheckedOutViewModelBuilder : IDeleteUserDocumentCheckedOutViewModelBuilder
    {
        /// <summary>
        /// Validator to validate that the <see cref="User"/> has no documents checked out to them.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutValidator _validator;

        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the view model with.
        /// </summary>
        private DeleteUserDocumentCheckedOutRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserDocumentCheckedOutValidator">Validator to validate that the <see cref="User"/> being deleted has no <see cref="Document"/>(s) checked out to them.</param>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        public DeleteUserDocumentCheckedOutViewModelBuilder(
            IDeleteUserDocumentCheckedOutValidator deleteUserDocumentCheckedOutValidator,
            IDocumentService documentService)
        {
            _validator = deleteUserDocumentCheckedOutValidator
                ?? throw new ArgumentNullException(nameof(deleteUserDocumentCheckedOutValidator), "Cannot be null");
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The user being deleted.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentCheckedOutViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentCheckedOutRequest"/> to build the <see cref="DeleteUserDocumentCheckedOutViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentCheckedOutViewModelBuilder SetDomainModel(DeleteUserDocumentCheckedOutRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutViewModel"/>.</returns>
        public DeleteUserDocumentCheckedOutViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserDocumentCheckedOutViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserDocumentCheckedOutViewModel
                {
                    UserId = _user.Id
                };
                if (_validator.CanBeDeleted(_user) == false)
                {
                    viewModel.Documents = _documentService.GetCheckedOutDocumentsForUser(_user)
                        .Select(document => new DeleteUserDocumentCheckedOutItemViewModel(document)
                        {
                            CheckedOutUserId = _user.Id
                        });
                }
            }
            else
            {
                viewModel = new DeleteUserDocumentCheckedOutViewModel(_domainModel);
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