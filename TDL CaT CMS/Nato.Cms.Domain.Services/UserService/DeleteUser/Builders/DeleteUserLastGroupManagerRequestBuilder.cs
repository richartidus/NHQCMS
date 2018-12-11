using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>
    /// </summary>
    public class DeleteUserLastGroupManagerRequestBuilder : IDeleteUserLastGroupManagerRequestBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Group"/> entitities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerRequestBuilder"/> class.
        /// </summary>
        /// <param name="groupService">Service to interact with <see cref="Group"/> entities.</param>
        public DeleteUserLastGroupManagerRequestBuilder(
            IGroupService groupService)
        {
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserLastGroupManagerRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserLastGroupManagerRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }


        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        public DeleteUserLastGroupManagerRequest Build()
        {
            Validate();
            var usersManagerAccounts = _user.Accounts
                .Where(a => a.Status == Models.Enums.AccountStatus.Activated
                    && a.Role == Models.Enums.AccountRole.GroupManager)
                .ToList();
            var groups = usersManagerAccounts
                .Select(g => g.Group)
                .Where(g => g.Accounts
                    .Where(a => a.Role == Models.Enums.AccountRole.GroupManager)
                    .Count() < 2);
            return new DeleteUserLastGroupManagerRequest()
            {
                GroupsUserIsLastGroupManagerOf = groups,
                UserId = _user.Id
            };
        }

        /// <summary>
        /// Method for ensureing the builder is in the correct state to build.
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
