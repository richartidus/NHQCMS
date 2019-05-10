using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.
    /// </summary>
    public class DeleteUserGlobalRoleRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Validator to get details from.
        /// </summary>
        private readonly IDeleteUserGlobalRoleValidator _validator;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleRequestBuilder"/> class.
        /// </summary>
        /// <param name="validator">The <see cref="DeleteUserGlobalRoleValidator"/> to set.</param>
        public DeleteUserGlobalRoleRequestBuilder(
            IDeleteUserGlobalRoleValidator validator)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.GlobalRole;

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserGlobalRoleRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            return new DeleteUserGlobalRoleRequest()
            {
                UserId = _user.Id,
                IsDirector = _validator.IsDirector(_user),
                IsDeputyDirector = _validator.IsDeputyDirector(_user),
                IsNationalCoViceChairman = _validator.IsNationalCoViceChairman(_user),
                IsDgims = _validator.IsDgims(_user),
                IsLastiHubPublishingMember = _validator.IsLastMemberOfIHubPublishing(_user),
            };
        }

        /// <summary>
        /// Method for ensuring the builder is in the correct state to build.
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
