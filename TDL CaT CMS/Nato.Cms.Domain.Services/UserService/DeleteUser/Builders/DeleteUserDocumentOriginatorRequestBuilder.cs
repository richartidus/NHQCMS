using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/> class.
        /// </summary>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public DeleteUserDocumentOriginatorRequestBuilder(IImsDocumentService imsDocumentService)
        {
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.DocumentOriginator;

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            return new DeleteUserDocumentOriginatorRequest()
            {
                OriginatorsDocuments = _imsDocumentService.GetOriginatorUserDocuments(_user),
                UserId = _user.Id
            };
        }

        /// <summary>
        /// Method for ensuring that the builder is in the correct state to build.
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
