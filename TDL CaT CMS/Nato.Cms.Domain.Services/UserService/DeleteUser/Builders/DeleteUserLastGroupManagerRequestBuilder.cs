using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>.
    /// </summary>
    public class DeleteUserLastGroupManagerRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Service for interaction with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerRequestBuilder"/> class.
        /// </summary>
        /// <param name="groupService">Service to interact with <see cref="Group"/> entities.</param>
        /// <param name="accountService">Service to interact with <see cref="Account"/> entities.</param>
        public DeleteUserLastGroupManagerRequestBuilder(
            IGroupService groupService,
            IAccountService accountService)
        {
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.LastGroupManager;

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            var groups = _accountService.GetGroupsWithLastInRoleForUser(_user, AccountRole.GroupManager);
            return new DeleteUserLastGroupManagerRequest()
            {
                Groups = groups,
                UserId = _user.Id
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
