using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="AssignNewUserViewModel"/>.
    /// </summary>
    public class AssignNewHeadOfDelegationViewModelBuilder : IAssignNewHeadOfDelegationViewModelBuilder
    {
        /// <summary>
        /// Service to interact with user entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service to interact with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Group for reassigning <see cref="AccountRole.HeadOfDelegation"/> for.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The model being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// User being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewHeadOfDelegationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service for interacting with user instances.</param>
        /// <param name="accountService">Service for inteacting with <see cref="Account"/> instances.</param>
        public AssignNewHeadOfDelegationViewModelBuilder(
            IUserService userService,
            IAccountService accountService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(accountService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public AssignNewHeadOfDelegationViewModelBuilder SetUserBeingDeleted(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="Group"/> to reassign the <see cref="AccountRole.HeadOfDelegation"/> for.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to reassign the <see cref="AccountRole.HeadOfDelegation"/> for.</param>
        /// <returns>This builder.</returns>
        public AssignNewHeadOfDelegationViewModelBuilder SetGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        public AssignNewUserViewModel Build()
        {
            Validate();
            _modelBeingBuilt = new AssignNewUserViewModel()
            {
                Context = AssignNewUserContext.NewHeadOfDelegation,
                UserId = _user.Id,
                ContextId = _group.Id
            };
            _modelBeingBuilt.NewUsers = BuildSelectList();

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Method for building the <see cref="SelectList"/> of new <see cref="User"/>s to assign.
        /// </summary>
        /// <returns>A built <see cref="SelectList"/> of new <see cref="User"/>s to select.</returns>
        /// <remarks>Returned <see cref="SelectList"/> should not contain <see cref="User"/> that is the last
        /// <see cref="AccountRole.GroupManager"/> for the given <see cref="Group"/>.</remarks>
        private SelectList BuildSelectList()
        {
            var eligibleUsers = _userService.GetAll()
                .ToList()
                .Where(user => user.IsNatoSupportStaff()
                && user != _user
                && _accountService.IsUserLastInRoleForGivenGroup(user, AccountRole.GroupManager, _group) == false);

            if (eligibleUsers.Count() > 0)
            {
                _modelBeingBuilt.HasEligibleUsers = true;
            }

            var usersToSelect = eligibleUsers
                .Select(
                user =>
                new
                {
                    user.Id,
                    user.DisplayName
                });

            return new SelectList(usersToSelect, "Id", "DisplayName");
        }

        /// <summary>
        /// Method for ensuring that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUserBeingDeleted)} not called.", nameof(_user));
            }

            if (_group == null)
            {
                throw new BuilderException($"{nameof(SetGroup)} not called.", nameof(_group));
            }
        }
    }
}