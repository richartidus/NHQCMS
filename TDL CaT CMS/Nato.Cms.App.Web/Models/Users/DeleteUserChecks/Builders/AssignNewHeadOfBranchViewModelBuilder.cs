using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using BranchEntity = Nato.Cms.Domain.Models.Branch;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="AssignNewUserViewModel"/>
    /// </summary>
    public class AssignNewHeadOfBranchViewModelBuilder : IAssignNewHeadOfBranchViewModelBuilder
    {
        /// <summary>
        /// Service for deleting user.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service to interact with user entitites.
        /// </summary>
        private IUserService _userService;

        /// <summary>
        /// Branch for reasigning head of.
        /// </summary>
        private BranchEntity _branch;

        /// <summary>
        /// The model being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewHeadOfBranchViewModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service for interacting with a user.</param>
        public AssignNewHeadOfBranchViewModelBuilder(
            IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public AssignNewHeadOfBranchViewModelBuilder SetUserBeingDeleted(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the branch to reassign the head for.
        /// </summary>
        /// <param name="branch">The branch to reassign the head for.</param>
        /// <returns>This builder.</returns>
        public AssignNewHeadOfBranchViewModelBuilder SetBranch(BranchEntity branch)
        {
            _branch = branch;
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
                Context = AssignNewUserContext.NewBranchHead,
                UserId = _user.Id,
                ContextId = _branch.Id
            };
            _modelBeingBuilt.NewUsers = BuildSelectList();

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Method for building the <see cref="SelectList"/> of new <see cref="User"/>s to assign.
        /// </summary>
        /// <returns>A built <see cref="SelectList"/> of new <see cref="User"/>s to select.</returns>
        private SelectList BuildSelectList()
        {
            var eligibleUsers = _userService.GetAll()
                .ToList()
                .Where(user => user.IsNatoSupportStaff() && user != _user);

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

            if (_branch == null)
            {
                throw new BuilderException($"{nameof(_branch)} not called.", nameof(_branch));
            }
        }
    }
}