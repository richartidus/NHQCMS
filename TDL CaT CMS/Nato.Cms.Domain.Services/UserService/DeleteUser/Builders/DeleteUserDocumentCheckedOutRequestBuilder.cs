using System;
using System.Collections.Generic;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentCheckedOutRequest"/>.
    /// </summary>
    public class DeleteUserDocumentCheckedOutRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/> class.
        /// </summary>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        public DeleteUserDocumentCheckedOutRequestBuilder(IDocumentService documentService)
        {
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.DocumentCheckedOut;

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            return new DeleteUserDocumentCheckedOutRequest()
            {
                UserId = _user.Id,
                CheckedOutDocuments = GetCheckedOutDocuments()
            };
        }

        /// <summary>
        /// Method for getting all the <see cref="Document"/>s that are checked out to the <see cref="User"/>.
        /// </summary>
        /// <returns>All the <see cref="Document"/>s that are checked out to the <see cref="User"/>.</returns>
        private IEnumerable<Document> GetCheckedOutDocuments()
        {
            return _documentService.GetCheckedOutDocumentsForUser(_user);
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
