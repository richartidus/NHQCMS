using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building the <see cref="AssignNewUserViewModel"/>.
    /// </summary>
    public class AssignNewCollaborationOriginatorViewModelBuilder : IAssignNewCollaborationOriginatorViewModelBuilder
    {
        /// <summary>
        /// The <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/> to.
        /// </summary>
        private DocumentCollaboration _collaboration;

        /// <summary>
        /// The <see cref="AssignNewUserViewModel"/> being built.
        /// </summary>
        private AssignNewUserViewModel _modelBeingBuilt;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewCollaborationOriginatorViewModelBuilder"/> class.
        /// </summary>
        public AssignNewCollaborationOriginatorViewModelBuilder()
        {
        }

        /// <summary>
        /// Method for setting a <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to be reassigned new <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <returns>This builder.</returns>
        public IAssignNewCollaborationOriginatorViewModelBuilder SetCollaboration(DocumentCollaboration collaboration)
        {
            _collaboration = collaboration;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        public IAssignNewCollaborationOriginatorViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>This builder.</returns>
        public AssignNewUserViewModel Build()
        {
            Validate();
            _modelBeingBuilt = new AssignNewUserViewModel()
            {
                Context = AssignNewUserContext.NewCollaborationOriginator,
                UserId = _user.Id,
                ContextId = _collaboration.Id
            };

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Ensures that the builder is in the correct state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called.", nameof(_user));
            }

            if (_collaboration == null)
            {
                throw new BuilderException($"{nameof(SetCollaboration)} not called.", nameof(_collaboration));
            }
        }
    }
}