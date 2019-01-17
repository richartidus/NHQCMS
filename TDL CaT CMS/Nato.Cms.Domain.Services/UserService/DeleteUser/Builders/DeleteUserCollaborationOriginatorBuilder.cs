using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserCollaborationOriginatorRequest"/>.
    /// </summary>
    public class DeleteUserCollaborationOriginatorBuilder : IDeleteUserCollaborationOriginatorBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorRequest"/> with.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCollaborationOriginatorBuilder"/> class.
        /// </summary>
        /// <param name="collaborationService">Service for interaction with <see cref="DocumentCollaboration" /> entities.</param>
        public DeleteUserCollaborationOriginatorBuilder(
            IDocumentCollaborationService collaborationService)
        {
            _collaborationService = collaborationService
                ?? throw new ArgumentNullException(nameof(collaborationService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserCollaborationOriginatorBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserCollaborationOriginatorRequest"/>.</returns>
        public DeleteUserCollaborationOriginatorRequest Build()
        {
            Validate();
            return new DeleteUserCollaborationOriginatorRequest()
            {
                Collaborations = _collaborationService.GetAll()
                    .Where(collaboration => collaboration.OriginatorUser.Id == _user.Id)
                    .ToList(),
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
