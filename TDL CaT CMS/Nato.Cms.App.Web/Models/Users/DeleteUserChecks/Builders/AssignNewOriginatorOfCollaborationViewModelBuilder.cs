using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building the <see cref="AssignNewUserViewModel"/>.
    /// </summary>
    public class AssignNewOriginatorOfCollaborationViewModelBuilder : IAssignNewOriginatorOfCollaborationViewModelBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="User"/> entities.
        /// </summary>
        private IDeleteUserService _deleteUserService;

        /// <summary>
        /// The <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/> to. to.
        /// </summary>
        private DocumentCollaboration _collaboration;

        /// <summary>
        /// The model being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserService">Service for deleting <see cref="User"/>.</param>
        public AssignNewOriginatorOfCollaborationViewModelBuilder(
            IDeleteUserService deleteUserService)
        {
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting a <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to be reassigned new <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <returns>This builder.</returns>
        public AssignNewOriginatorOfCollaborationViewModelBuilder SetCollaboration(DocumentCollaboration collaboration)
        {
            _collaboration = collaboration;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public AssignNewOriginatorOfCollaborationViewModelBuilder SetUserBeingDeleted(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="AssignNewUserContext"/>.
        /// </summary>
        /// <returns>This builder.</returns>
        public AssignNewUserViewModel Build()
        {
            Validate();
            _modelBeingBuilt = new AssignNewUserViewModel()
            {
                Context = AssignNewUserContext.NewOriginatorOfCollaboration,
                UserId = _user.Id,
                ContextId = _collaboration.Id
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
            var eligibleUsers = _deleteUserService.GetUsersForNewOriginatorOfCollaboration(_collaboration, _user);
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
        /// Ensures that the builder is in the correct state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUserBeingDeleted)} not called.", nameof(_user));
            }

            if (_collaboration == null)
            {
                throw new BuilderException($"{nameof(_collaboration)} not called.", nameof(_collaboration));
            }
        }
    }
}