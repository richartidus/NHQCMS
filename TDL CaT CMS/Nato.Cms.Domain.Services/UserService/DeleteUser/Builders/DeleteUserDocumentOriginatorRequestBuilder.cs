using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorRequestBuilder
    {
        /// <summary>
        /// Validator to get details from.
        /// </summary>
        private readonly DeleteUserDocumentOriginatorValidator _validator;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorRequestBuilder"/> class.
        /// </summary>
        /// <param name="validator">The <see cref="DeleteUserDocumentOriginatorValidator"/> to set.</param>
        public DeleteUserDocumentOriginatorRequestBuilder(
            DeleteUserDocumentOriginatorValidator validator)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentOriginatorRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public DeleteUserDocumentOriginatorRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/>.</returns>
        public DeleteUserDocumentOriginatorRequest Build()
        {
            Validate();
            return new DeleteUserDocumentOriginatorRequest()
            {
                OriginatorsDocuments = _validator.GetOriginatorsDocuments(_user),
                User = _user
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
