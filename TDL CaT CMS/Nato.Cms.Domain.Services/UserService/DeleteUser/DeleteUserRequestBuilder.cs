using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Builder for building the <see cref="DeleteUserRequest"/> object.
    /// </summary>
    public class DeleteUserRequestBuilder
    {
        /// <summary>
        /// The validator to get the request details from.
        /// </summary>
        private readonly DeleteUserValidator _validator;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        private readonly DeleteUserGlobalRoleRequestBuilder _globalRoleRequestBuilder;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserRequestBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public DeleteUserRequestBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
            }

            _validator = new DeleteUserValidator(unitOfWork);
            _globalRoleRequestBuilder = new DeleteUserGlobalRoleRequestBuilder(_validator.GlobalRoleValidator);
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public DeleteUserRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserRequest"/> object.
        /// </summary>
        /// <returns>The <see cref="DeleteUserRequest"/> object.</returns>
        public DeleteUserRequest Build()
        {
            Validate();
            var deleteUserRequest = new DeleteUserRequest()
            {
                User = _user,
                GlobalRoleCheck = BuildGlobalRoleRequest()
            };

            return deleteUserRequest;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        /// <returns>a <see cref="DeleteUserGlobalRoleRequest"/> object.</returns>
        private DeleteUserGlobalRoleRequest BuildGlobalRoleRequest()
        {
            return _globalRoleRequestBuilder
                .SetUser(_user)
                .Build();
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
