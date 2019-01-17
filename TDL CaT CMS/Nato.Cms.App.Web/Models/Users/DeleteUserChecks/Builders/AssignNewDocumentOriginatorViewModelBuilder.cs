using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="AssignNewUserViewModel"/>.
    /// </summary>
    public class AssignNewDocumentOriginatorViewModelBuilder : IAssignNewDocumentOriginatorViewModelBuilder
    {
        /// <summary>
        /// Service for deleting a <see cref="User"/>.
        /// </summary>
        private IDeleteUserService _deleteUserService;

        /// <summary>
        /// The <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> to.
        /// </summary>
        private ImsDocument _document;

        /// <summary>
        /// The <see cref="AssignNewUserViewModel"/> being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewDocumentOriginatorViewModelBuilder"/> class.
        /// </summary>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        public AssignNewDocumentOriginatorViewModelBuilder(
            IDeleteUserService deleteUserService)
        {
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public IAssignNewDocumentOriginatorViewModelBuilder SetUserBeingDeleted(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="ImsDocument"/> to reassign the <see cref="ImsDocument.OriginatingUser"/> for.
        /// </summary>
        /// <param name="document">The <see cref="ImsDocument"/> to reassign the <see cref="ImsDocument.OriginatorUser"/> for.</param>
        /// <returns>This builder.</returns>
        public IAssignNewDocumentOriginatorViewModelBuilder SetDocument(ImsDocument document)
        {
            _document = document;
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
                Context = AssignNewUserContext.NewDocumentOriginator,
                UserId = _user.Id,
                ContextId = _document.Id
            };
            _modelBeingBuilt.NewUsers = BuildSelectList();

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Method for building the <see cref="SelectList"/> of new <see cref="User"/>(s) to assign.
        /// </summary>
        /// <returns>A built <see cref="SelectList"/> of new <see cref="User"/>(s) to select.</returns>
        private SelectList BuildSelectList()
        {
            var eligibleUsers = _deleteUserService.GetUsersForNewDocumentOriginator(_document, _user);

            if (eligibleUsers.Count > 0)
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

            if (_document == null)
            {
                throw new BuilderException($"{nameof(_document)} not called.", nameof(_document));
            }
        }
    }
}