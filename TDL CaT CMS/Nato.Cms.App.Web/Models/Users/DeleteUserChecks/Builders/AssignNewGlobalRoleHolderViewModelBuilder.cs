using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="AssignNewUserViewModel"/>.
    /// </summary>
    public class AssignNewGlobalRoleHolderViewModelBuilder : IAssignNewGlobalRoleHolderViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// The <see cref="AssignNewUserContext"/> in which to build.
        /// </summary>
        private AssignNewUserContext _context;

        /// <summary>
        /// The <see cref="AssignNewUserViewModel"/> being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewGlobalRoleHolderViewModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        public AssignNewGlobalRoleHolderViewModelBuilder(IUserService userService)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="AssignNewUserContext"/>.
        /// </summary>
        /// <param name="context">The <see cref="AssignNewUserContext"/> in which to build the <see cref="AssignNewUserViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public IAssignNewGlobalRoleHolderViewModelBuilder SetBuildContext(AssignNewUserContext context)
        {
            _context = context;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public IAssignNewGlobalRoleHolderViewModelBuilder SetUserBeingDeleted(User user)
        {
            _user = user;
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
                Context = _context,
                UserId = _user.Id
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
            var usersToSelect = GetUsersForNewGlobalRole()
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
        /// Method for getting all the <see cref="User"/>s who can be assigned to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        /// <returns>A list of <see cref="User"/>s that can be assigned to a <see cref="CmsGlobalRole"/>.</returns>
        private IEnumerable<User> GetUsersForNewGlobalRole()
        {
            var users = _userService.GetAll()
                .ToList()
                .Where(user => user.Id != _user.Id && user.IsNatoSupportStaff());

            if (users.Count() > 0)
            {
                _modelBeingBuilt.HasEligibleUsers = true;
            }

            return users;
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

            if (!_context.IsNewGlobalRole())
            {
                throw new BuilderException($"{nameof(SetBuildContext)} was given an incorrect context", nameof(_context));
            }
        }
    }
}